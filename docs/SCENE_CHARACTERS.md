# 场景人物（Scene Characters）

> **白发 / 白边 / 头部透底**：请先读 [NPC_SPRITE_WHITE_HAIR_AND_TRANSPARENCY.md](./NPC_SPRITE_WHITE_HAIR_AND_TRANSPARENCY.md)（AI 与开发者必读）。

## 目的

各关卡/场景中的 **NPC、待机路人** 与可操控主角分离管理：每个场景独占一个文件夹，公共绘制与动画逻辑放在 `SceneCharacters/Common`。

## 目录约定

```
src/WyjhlPixel.Game/SceneCharacters/
├─ Common/                 # 跨场景复用：摆放、NPC 待机动画、缩放、脚底绘制
└─ NewcomerVillage/        # 新手村场景人物（配置、纹理处理、绘制分发、动画状态）
   ├─ Config/
   ├─ Drawing/
   ├─ Placement/
   └─ Animation/
```

后续新场景（例如 `MainCity/`）在 `SceneCharacters/` 下新增同名文件夹，并在该场景的 `WorldDrawer` / 深度队列中注册本场景 `*SceneCharacterPlacements`。

## NPC 待机动画（全项目统一）

**入口**：`SceneCharacterNpcAnimationDrawer.Draw`  
**规格**：`SceneCharacterNpcAnimationSpec` + `SceneCharacterNpcAnimationSpecFactory`  
**默认效果**：插帧 Hold（`0,0→1,1→…→n,n→…→0,0`，硬切、无叠化）

### 新 NPC 接入步骤

1. 精灵表横向多帧 + 各帧裁剪/脚点配置（参考农夫 `*FarmerSprite*`）。
2. 在场景 `Config` 中提供动画规格，例如：
   ```csharp
   public static SceneCharacterNpcAnimationSpec Spec =>
     SceneCharacterNpcAnimationSpecFactory.CreateStandardBreath(MyNpcSpriteConfig.FrameCount);
   ```
3. 场景 `*Drawer` 中调用：
   ```csharp
   SceneCharacterNpcAnimationDrawer.Draw(
     spriteBatch, elapsedSeconds, MyNpcBreathAnimationConfig.Spec,
     worldBottomCenter, cameraZoom, layerDepth,
     (batch, frame, alpha, feet, zoom, depth) =>
       MyNpcFrameDrawer.Draw(batch, texture, frame, feet, zoom, depth, alpha));
   ```
4. 若精灵表已含手绘中间帧，使用：
   `SceneCharacterNpcAnimationSpecFactory.CreateInterpHoldSequence(new[] { 0,0,1,1,2,2, … })`

### 切换方式（`SceneCharacterBreathTransitionMode`）

| 模式 | 说明 |
|------|------|
| `InterpHold`（默认） | 关键帧各多停一步，硬切 |
| `HardCut` | 往返各帧只停一次 |
| `Crossfade` | Hold + 叠化过渡（易重影） |

全局默认参数：`SceneCharacterNpcAnimationDefaults`。

## 资源

| 键 | 路径 |
|----|------|
| 农夫 | `Content/Sprites/NewcomerVillage/farmer.png` |
| 农妇 | `Content/Sprites/NewcomerVillage/woman-farmer.jpg`（1248×832，S115） |
| 钓翁 | `Content/Sprites/NewcomerVillage/fisherman-s124.png`（四帧甩竿，S124） |

在 `Content.mgcb` 登记后，由 `NewcomerVillageSceneCharacterContentKeys` 引用。

## 农夫 / 农妇（预览）

| NPC | 区块 | Id |
|-----|------|-----|
| 农夫 | S080 | `NewcomerVillageSceneCharacterIds.Farmer` |
| 农妇 | S115 | `NewcomerVillageSceneCharacterIds.WomanFarmer` |

## 农夫（S080）

- **动画**：经 `SceneCharacterNpcAnimationDrawer`（`NewcomerVillageFarmerBreathAnimationConfig.Spec`）。
- **裁剪/脚点**：`NewcomerVillageFarmerSpriteConfig` / `NewcomerVillageFarmerSpriteTrimFrameRects`（素材更新后需与 PNG 同步）。
- **摆放**：区块 **S080** 中心（`NewcomerVillageFarmerPlacementConfig.SectorId = 80`）。
- **绘制**：抠图后实测矩形 + 脚底锚定 + `scale=44÷当前帧裁剪高度`（与主角同规则）；**勿**对加载纹理做列平移。
- **碰撞**：`NewcomerVillageFarmerCollisionConfig` 圆形阻挡。
- **排序**：`WorldDepthDrawQueueBuilder`，类型 `WorldDepthDrawKind.SceneCharacter`。

## 调试

按 **G** 打开区块网格，走到 S080 / S115 附近对比 NPC 与主角身高、遮挡关系。

## 农妇（S115）

与农夫相同：`SceneCharacterNpcAnimationDrawer`、插帧 Hold、按帧 `44÷裁剪高度` 与主角同高、圆形阻挡。配置前缀 `NewcomerVillageWomanFarmer*`。

## 钓翁（河畔）

- **动画**：四帧甩竿；抛出后在收势帧停顿约 2.5s 再循环（`NewcomerVillageFishermanS124CastAnimationConfig`）。
- **精灵表**：`fisherman-s124.png`，由 `scripts/build_fisherman_s124_sheet.py` 整理横排。
- **摆放**：**S046–S058** 中点偏东（靠河，`NewcomerVillageFishermanS124PlacementConfig`）。
- **缩放**：与主角/NPC 相同（44 逻辑像素高）。

## 道士 S100（白发标杆）

- **资源**：`Content/Sprites/NewcomerVillage/taoist-s100.png`（**勿** 用脚本随意改写 PNG 抠图；运行时内存处理）。
- **纹理**：`TaoistS100TextureProcessor` → `ProcessTaoistS100`（见 [NPC_SPRITE_WHITE_HAIR_AND_TRANSPARENCY.md](./NPC_SPRITE_WHITE_HAIR_AND_TRANSPARENCY.md)）。
- **绘制**：`NewcomerVillageTaoistS100FootPinnedDrawInvoker` + 浅暖灰 1px 描边（`NewcomerVillageTaoistS100OutlineConfig`）。
- **新增同类白发 NPC**：复用上述处理器与描边模式，**禁止** 对须发角色使用标准 `RunHaloStrip` 全套。
