# 新手村：矢量圆形碰撞

## 边界数据来源（重要）

物理障碍线段 **直接来自** `VillageBaseMap_Collision.png`：

1. 启动时 `GetData` 读入 `MapCollisionPixelBuffer`（1024×1024 等）
2. `MapCollisionBitmapHorizontal/VerticalEdgeExtractor` 扫描**相邻纹理像素**亮度是否跨过 128
3. 每条黑白交界生成世界坐标 `WalkabilityBoundarySegment`
4. `MapBoundarySegmentMerger` 合并共线碎段 → `ObstacleSegment`

**不再**用 4px 格子中心单点推断边界（旧 `MapAnalyzedWalkabilityBoundaryBuilder` 路径已弃用于物理）。

4px `BlockedMask` 仅作 MTV 兜底：格内**逐世界像素**栅格化 PNG（`MapPhysicsBlockedCellRasterizer`）。`MapForcedWalkablePatchConfig` 的楼梯补丁会同时影响采样、4px 掩码和边界线段过滤。宝箱与建筑相同：由精灵不透明像素写入 8×8 建筑格后再并入 4px 物理掩码。

## 垂直校准

`NewcomerVillagePlayerPhysicsConfig.CollisionMaskOffsetY`：经 `CollisionMaskOffsetYApplier` 统一符号——**正值=碰撞内容上移**（屏幕 Y 减小）。采样、边界世界坐标、M/N 叠图共用。

## 启动日志

```
[MapPhysics] 边界来源=VillageBaseMap_Collision.png 像素交界
[MapPhysics] 物理障碍线段数=...
```

## 移动

**分离轴滑墙（Wall Sliding）**：`CircleObstacleDualOrderSlideSolver` 同时尝试 XY / YX，取沿输入方向位移更大者；斜向贴墙可滑过。

**网格兜底（减轻空气墙）**：默认 `GridBackstopCenterOnly` 只检圆心；`GridBackstopKeepPartialSlide` 在阻挡时尽量保留单轴位移，避免整帧回退卡死。

## 前景遮挡

碰撞图绿色像素表示「可穿行前景」：人物可走过，但 `ForegroundOverlayTextureBuilder` 会复制同位置底图像素，在人物与实体绘制后再覆盖一次。

碰撞图**蓝色**像素表示**水域**：不可行走（`MapCollisionWaterPixelClassifier`）。流水由 `scripts/generate_water_flow_frames.py` 生成 `water_frame_*`（半透明波纹/岸边泡沫）与 `water_highlight_frame_*`（流纹反光）；运行时底图 → Alpha 水体 → Additive 高亮 → 实体。

## 为何视觉有遮挡仍能走入？

1. **只认碰撞 PNG**：底图上的树、河水等装饰不会自动挡人；`VillageBaseMap_Collision.png` 该处须为**黑色**才阻挡。
2. **B 灰块与实机一致**：某格无灰/半透 = 该 8×8 区域内碰撞图采样为可走；若与画面对不上，用 **M/N** 叠图查错位或补画黑区。
3. **圆心在脚底上方 6px**：河岸等竖向错位时，可能出现脚在水里但圆心仍在草地上；兜底已同时检测脚底与圆心。

## 底图与碰撞图叠放对照

**M / F3**：启动默认全屏对照（底图 + 粉红碰撞 PNG 叠放）。**N**：游戏镜头下叠放同一碰撞层。**1/2/3**：仅叠图 / 仅底图 / 仅碰撞图。与 **B** 灰格 overlay 无关。详见 [DEBUG_REPORTING.md](DEBUG_REPORTING.md)。

## 调参

| 配置 | 作用 |
|------|------|
| `CollisionMaskOffsetY` | 灰块整体上下对齐（当前 **5**，对照模式与物理共用；正值=阻挡区上移） |
| `CircleRadius` | 圆半径 |
| `MinSegmentLength` | 4，过滤碎段 |
