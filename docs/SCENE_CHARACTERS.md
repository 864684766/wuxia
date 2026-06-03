# 场景人物（Scene Characters）

## 目的

各关卡/场景中的 **NPC、待机路人** 与可操控主角分离管理：每个场景独占一个文件夹，公共绘制与动画逻辑放在 `SceneCharacters/Common`。

## 目录约定

```
src/WyjhlPixel.Game/SceneCharacters/
├─ Common/                 # 跨场景复用：摆放条目、呼吸动画、与主角等高缩放、底边中心绘制
└─ NewcomerVillage/        # 新手村场景人物（配置、纹理处理、绘制分发、动画状态）
   ├─ Config/
   ├─ Drawing/
   ├─ Placement/
   └─ Animation/
```

后续新场景（例如 `MainCity/`）在 `SceneCharacters/` 下新增同名文件夹，并在该场景的 `WorldDrawer` / 深度队列中注册本场景 `*SceneCharacterPlacements`。

## 资源

| 键 | 路径 |
|----|------|
| 农夫 | `Content/Sprites/NewcomerVillage/farmer.png` |

在 `Content.mgcb` 登记后，由 `NewcomerVillageSceneCharacterContentKeys` 引用。

## 农夫（预览）

- **动画**：3×512×1024 列；**硬切**（默认，无叠化）`0→1→2→1→0`；备选 `TransitionMode=Crossfade`。
- **裁剪/脚点**：`NewcomerVillageFarmerSpriteConfig`（素材更新后需与 PNG 同步）。
- **摆放**：区块 **S080** 中心（`NewcomerVillageFarmerPlacementConfig.SectorId = 80`）。
- **绘制**：`NewcomerVillageFarmerSpriteTrimFrameRects`（绝对纹理坐标，含列偏移）+ 脚底锚定原点 + 统一 `scale=44÷504`；固定 `WorldBottomCenter`。勿用整列 `512×1024` 或 `44÷1024`。
- **碰撞**：`NewcomerVillageFarmerCollisionConfig` 圆形阻挡，主角不可穿过。
- **呈现**：`FillPresentationToWindow=true` 时离屏画面 **铺满窗口**（PointClamp，无黑边）；关闭后退回整数倍居中（可留黑边）。
- **过渡**（`NewcomerVillageFarmerBreathAnimationConfig.TransitionMode`）：

| 模式 | 说明 | 推荐 |
|------|------|------|
| `HardCut`（默认） | 仅 Hold，瞬间切帧 | 像素风常用 |
| `Crossfade` | 相邻帧 Alpha 叠化 | 易重影，不推荐 |

其它常见做法（未实现）：加中间过渡帧美术、拉长 Hold 重复步（如 `0,0,1,1,2,2,1,1`）、整图缩放 tween（仍会糊）。
- **排序**：与建筑/主角同一 `WorldDepthDrawQueueBuilder` 队列，类型 `WorldDepthDrawKind.SceneCharacter`。

## 调试

按 **G** 打开区块网格，走到 S080 附近对比农夫与主角身高、遮挡关系。
