# 新手村行走：碰撞底图模式

> **人物移动**已改为矢量物理，见 [PHYSICS_COLLISION.md](PHYSICS_COLLISION.md)。  
> 本文档描述碰撞 PNG 数据与调试 overlay。

## 规则

| 来源 | 判定 |
|------|------|
| `VillageBaseMap_Collision.png` | 世界坐标映射到碰撞图像素：亮度 &lt; 128 → 阻挡 |
| `buildSprites` | 精灵不透明像素 → 8×8 建筑格阻挡（含装饰 **#15** 完整石砌水池；旧 **#6** 水池摆放已移除） |
| `Chest_SpriteSheet.png` | 宝箱不透明像素 → 8×8 格阻挡（位置见 `TreasureChestPlacementConfig`，缩放见 `TreasureChestCollisionScaleConfig`） |
| `MapBuildingEntranceCorridorPatchConfig` | 入口矩形 → 强制可走 |
| 绿色碰撞图像素 | 可穿行，并从底图生成前景遮挡层覆盖人物 |
| `MapForcedWalkablePatchConfig` | 楼梯/桥口空气墙修正：强制可走并过滤内部边界线段 |

## 人物碰撞（方向 + 分级边距）

1. **脚底线**（左/中/右）始终参与判定。  
2. **行进方向前探点**（右/左/上/下移动时追加）。  
3. **分级障碍膨胀**（碰撞图像素，黑区向外「变厚」）：

| 场景 | 脚底线膨胀 | 前探点膨胀 |
|------|------------|------------|
| 开阔岸边/草地 | `PlayerSafetyObstacleInflatePixels`（默认 2） | 2 |
| 窄道/桥梁（可走跨度 ≤ `NarrowCorridorMaxSpanPixels`） | `NarrowPathFootObstacleInflatePixels`（1） | `NarrowPathLeadObstacleInflatePixels`（0） |

窄道自动检测：按移动轴向扫描连续可走宽度/高度，**无需手写桥列表**，减轻空气墙。

调试 overlay 仍用 `ObstacleInflatePixels = 1`（略粗于角色判定，便于对照）。

## 调参

| 配置 | 作用 |
|------|------|
| `PlayerSafetyObstacleInflatePixels` | 开阔区与岸边距离（加大=离水/崖更远） |
| `NarrowCorridorMaxSpanPixels` | 多窄算「窄道」（加大=更少桥被当成窄道） |
| `NarrowPathLeadObstacleInflatePixels` | 桥上/楼梯前探（0=最易通过） |
| `ForwardLead` | 水平前探距离（过大易在桥端卡墙） |
| `LateralHalfWidth` | 脚底横向采样宽度 |

## 修改阻挡

改 `VillageBaseMap_Collision.png`（黑=挡，白=走，绿=可走且前景遮挡）后 `dotnet build` 重启；桥面须为白色或绿色可走。

## 调试

见 [DEBUG_REPORTING.md](DEBUG_REPORTING.md).
