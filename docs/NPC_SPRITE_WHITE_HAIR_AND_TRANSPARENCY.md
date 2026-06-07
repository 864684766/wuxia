# NPC 精灵：白边、白发与头部透底

> **AI / 开发者必读**：新增或修改场景 NPC 贴图、纹理后处理、绘制逻辑前，请先阅读本文。  
> 参考实现：**道士 S100**（`taoist-s100.png`）。

## 1. 现象与根因

| 现象 | 常见根因 |
|------|----------|
| 人物外圈 **白边 / 光晕** | PS 白底导出残留、贴边半透明抗锯齿像素，或被 `UserRoleOpaqueBodyEnforcer` 强制不透明后仍带浅色 |
| **仅画偏移描边** 仍见白边 | 白边像素在 **精灵本体上**（不透明），画在背后的描边盖不住 |
| **头部 / 须发变透明** | 对贴边 **中性白发**（如 `#FFFFFF`）执行了通用 `RunHaloStrip` / `RunChromaStrip`，误当白底删除 |
| **部分帧** 问题更明显 | 各帧 matte 残留量不同；须发区内部有小透明缝 |

**关键结论**：带 **白发 / 白须 / 白围裙** 的角色，**不能** 直接使用农夫那套「标准抠图 + 全套光晕剥离」。

---

## 2. 成熟项目常见做法（美术 + 程序）

### 美术侧（长期推荐）

1. **透明底 PNG 导出**，避免白底合并产生抗锯齿 fringe。
2. **源图自带 1px 深色描边**（或在引擎里统一画描边，见下文）。
3. **须发避免纯 `#FFFFFF`**：改用银白 / 米白 / 暖灰白（如 `#E8E4DC`、`#D8D4CC`），与 UI 高光、白底 key 区分开；**不是必须改色**，但新角色更省心。
4. 纯 `#FFFFFF` 仅用于 UI、特效，不用于大面积须发（若仍用纯白，程序侧须走本文 **ProcessTaoistS100** 路径）。

### 程序侧（本项目约定）

采用 **「加载时内存清理 + 绘制时描边」** 双轨，**不修改磁盘 PNG**（除非美术主动换资源）：

| 阶段 | 做什么 | 不做什么 |
|------|--------|----------|
| **加载** | 填孔 → 去半透明 fringe → 去 **带色相** matte → 须发簇填缝 → 再填孔 → 强制不透明 | ❌ 对道士类角色跑 `RunHaloStrip` / `RunChromaStrip` / `RunNeutralGrayStrip` |
| **绘制** | 脚底锚定 + **浅暖灰 1px 描边**（屏幕像素，8 方向） | ❌ 仅靠描边解决本体上的白像素 |

---

## 3. 本项目实现（道士 S100 标杆）

### 3.1 纹理后处理入口

```text
Game1.cs
  └─ TaoistS100TextureProcessor.Process(raw, device)
       └─ SceneCharacterNpcTextureProcessor.ProcessTaoistS100(...)
```

**流水线**（仅 GPU 内存，不改 PNG）：

1. `PrepareWhiteBackgroundHairSafePixels` — 连通抠白 / 填孔（保留体内白发）
2. `SceneCharacterTaoistDrawEdgeStripRunner.Run` — 见 3.2
3. `FillInteriorHolesAggressively`
4. `UserRoleOpaqueBodyEnforcer.Enforce`
5. `SceneCharacterAuthorTransparencyPreserver.Restore`（若有作者透明）

### 3.2 道士专用去边（`SceneCharacterTaoistDrawEdgeStripRunner`）

**仅包含以下三步**（顺序固定）：

1. `BuildingSpriteEdgeAlphaStripper` — 去掉贴边 **半透明** fringe（α &lt; 232 且邻接透明）
2. `SceneCharacterTaoistMatteFringeStripper` — 去掉贴边 **彩色** matte（浅绿、暖色 PS 残留）；**跳过** `SceneCharacterTaoistWhiteHairRules.IsWhiteHairFamily`
3. `SceneCharacterTaoistWhiteHairCoalescer` — 帧 **上部 2/3**、按行 **白发簇**（间距 ≤3px，不跨帧）填平透明缝与暖色杂点

**禁止** 在此流水线中加入：

- `SceneCharacterNpcEdgeStripPassRunner.RunHaloStrip`
- `RunChromaStrip` / `RunNeutralGrayStrip`

否则会剥掉轮廓上的 `(255,255,255)`，出现 **头部透底**。

### 3.3 中性白发保护规则（`SceneCharacterTaoistWhiteHairRules`）

下列像素在去 **彩色** matte 时 **保留**：

- `min(R,G,B) ≥ 230` 且 `max(R,G,B) - min(R,G,B) ≤ 35`
- 或 `min(R,G,B) ≥ 220` 且 色差 `≤ 8`

带明显 **绿色主导** 的贴边像素（如 `(223,255,223)`）**不** 属于须发，应被 matte 剥离。

### 3.4 绘制描边（`NewcomerVillageTaoistS100FootPinnedDrawInvoker`）

- 配置：`NewcomerVillageTaoistS100OutlineConfig`
  - `Enabled` — 开关
  - `ScreenPixels` — 描边宽度（屏幕像素，默认 1）
  - `Color` — 浅暖灰 `(148, 142, 132)`（勿用纯黑，过重）
- 实现：`SceneCharacterSpriteBlackOutlineDrawer` — 8 方向偏移后先画描边，再画本体

---

## 4. 各 NPC 应选用的纹理处理器

| 角色类型 | 处理器 | 说明 |
|----------|--------|------|
| 农夫、普通 NPC | `SceneCharacterNpcTextureProcessor.Process` | 标准 key + 全套光晕剥离 |
| 农妇、乞丐 | `ProcessInteriorWhitePreserving` | 保留体内白块 + 光晕剥离 |
| 钓翁 | `ProcessConservativeWhiteKey` | 白须为主 |
| **白发 / 白须 / 白底须保护** | **`ProcessTaoistS100`** | 道士 S100；新角色同类须发可复用此路径 + 描边 |

新增 `*TextureProcessor.cs` 时，在 `Game1.cs` 加载处显式选用上表之一，**不要** 默认 `Process()`。

---

## 5. 新 NPC 接入检查清单

- [ ] 资源是否为 **透明底**（或白底但走 `PrepareWhiteBackgroundHairSafePixels`）？
- [ ] 是否有 **大面积白发 / 白须 / 白围裙**？
  - **是** → `ProcessTaoistS100`（或扩展同类流水线）+ 绘制描边；**禁止** 全套 halo strip
  - **否** → 按上表选 `Process` / `InteriorWhitePreserving` / `ConservativeWhiteKey`
- [ ] 是否需要在 `*FootPinnedDrawInvoker` 中启用 `SceneCharacterSpriteBlackOutlineDrawer`？
- [ ] 是否 **避免** 用脚本直接改写 `Content/Sprites/.../*.png` 做抠图实验？（应内存处理或美术重导）
- [ ] 素材更新后：裁剪矩形 / 脚点 / 动画帧配置是否与 PNG 同步？

---

## 6. 相关源码索引

| 文件 | 职责 |
|------|------|
| `SceneCharacters/Common/SceneCharacterNpcTextureProcessor.cs` | `ProcessTaoistS100`、`ProcessWhiteBackgroundHairSafe` |
| `SceneCharacters/Common/SceneCharacterTaoistDrawEdgeStripRunner.cs` | 道士去边三步流水线 |
| `SceneCharacters/Common/SceneCharacterTaoistMatteFringeStripper.cs` | 彩色 matte 剥离 |
| `SceneCharacters/Common/SceneCharacterTaoistWhiteHairRules.cs` | 中性白发判定 |
| `SceneCharacters/Common/SceneCharacterTaoistWhiteHairCoalescer.cs` | 须发区填缝 |
| `SceneCharacters/Common/SceneCharacterSpriteBlackOutlineDrawer.cs` | 通用偏移描边绘制 |
| `SceneCharacters/NewcomerVillage/Drawing/TaoistS100TextureProcessor.cs` | 道士加载入口 |
| `SceneCharacters/NewcomerVillage/Drawing/NewcomerVillageTaoistS100FootPinnedDrawInvoker.cs` | 道士绘制 + 描边 |
| `SceneCharacters/NewcomerVillage/Config/NewcomerVillageTaoistS100OutlineConfig.cs` | 描边颜色/宽度 |

---

## 7. 故障排查

| 症状 | 优先检查 |
|------|----------|
| 外圈白边 | 是否只画了描边、未走 `ProcessTaoistS100`？半透明 fringe 是否在 Enforce 前清除？ |
| 头/须透明 | 是否误加 `RunHaloStrip` 等？是否 strip 了 `IsWhiteHairFamily` 像素？ |
| 跨帧一条白线 | `WhiteHairCoalescer` 是否按簇（≤3px）而非整行合并？ |
| 描边太黑 / 太浅 | 改 `NewcomerVillageTaoistS100OutlineConfig.Color`，勿改 PNG |

---

## 8. 延伸阅读

- [SCENE_CHARACTERS.md](./SCENE_CHARACTERS.md) — 场景 NPC 目录与动画接入
- 道士精灵表整理脚本（可选，**勿** 作为运行时抠图替代）：`scripts/build_taoist_s100_sheet.py`
