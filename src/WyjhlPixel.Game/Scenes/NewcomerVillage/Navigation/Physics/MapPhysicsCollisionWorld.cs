using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 物理碰撞世界：障碍线段、空间索引与 4px 阻挡兜底网格。
/// </summary>
public sealed class MapPhysicsCollisionWorld
{
  /// <summary>全部障碍线段。</summary>
  public ObstacleSegment[] Segments { get; }

  /// <summary>线段空间索引。</summary>
  public ObstacleSegmentSpatialIndex SpatialIndex { get; }

  /// <summary>4px 物理阻挡掩码（与线段同源）。</summary>
  public MapAnalyzedBlockedMask BlockedMask { get; }

  /// <summary>地图宽（世界像素）。</summary>
  public int MapWidth { get; }

  /// <summary>地图高（世界像素）。</summary>
  public int MapHeight { get; }

  /// <summary>
  /// 创建物理世界。
  /// </summary>
  /// <param name="segments">障碍线段。</param>
  /// <param name="spatialIndex">空间索引。</param>
  /// <param name="blockedMask">阻挡兜底掩码。</param>
  /// <param name="mapWidth">地图宽。</param>
  /// <param name="mapHeight">地图高。</param>
  public MapPhysicsCollisionWorld(
    ObstacleSegment[] segments,
    ObstacleSegmentSpatialIndex spatialIndex,
    MapAnalyzedBlockedMask blockedMask,
    int mapWidth,
    int mapHeight)
  {
    Segments = segments;
    SpatialIndex = spatialIndex;
    BlockedMask = blockedMask;
    MapWidth = mapWidth;
    MapHeight = mapHeight;
  }
}
