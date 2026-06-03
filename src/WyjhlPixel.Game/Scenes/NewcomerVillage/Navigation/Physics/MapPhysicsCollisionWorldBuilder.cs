using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 由碰撞 PNG 像素交界与建筑构建物理世界。
/// </summary>
public static class MapPhysicsCollisionWorldBuilder
{
  /// <summary>
  /// 构建物理世界。
  /// </summary>
  /// <param name="baseMap">底图。</param>
  /// <param name="collisionMap">碰撞底图 PNG。</param>
  /// <param name="buildSprites">建筑精灵表。</param>
  /// <param name="chestTexture">宝箱纹理。</param>
  /// <returns>物理世界。</returns>
  public static MapPhysicsCollisionWorld Build(
    Texture2D baseMap,
    Texture2D collisionMap,
    Texture2D buildSprites,
    Texture2D chestTexture)
  {
    MapPhysicsCollisionMapSizeLogger.Log(baseMap, collisionMap);
    int cell = NewcomerVillagePlayerPhysicsConfig.SegmentExtractionCellSize;
    var buffer = MapCollisionPixelBufferBuilder.Build(baseMap, collisionMap);
    var grid8 = MapWalkabilityGridBuilder.Build(baseMap);
    var buildings = MapBuildingBlockMaskBuilder.Build(
      grid8, buildSprites, chestTexture);
    var grid = MapPhysicsGridBuilder.Build(baseMap, cell);
    var mask = BuildBlockedMask(buffer, buildings, grid);
    var boundary = MapCollisionBitmapBoundarySegmentBuilder.Build(buffer);
    MapPhysicsCollisionBitmapBoundaryLogger.Log(buffer, boundary);
    var obstacles = ObstacleSegmentArrayBuilder.Build(boundary);
    var index = BuildSpatialIndex(obstacles, baseMap);
    return new MapPhysicsCollisionWorld(
      obstacles, index, mask, baseMap.Width, baseMap.Height);
  }

  private static MapAnalyzedBlockedMask BuildBlockedMask(
    MapCollisionPixelBuffer buffer,
    bool[,] buildings,
    MapWalkabilityGrid grid)
  {
    var blocked = MapPhysicsBlockedMaskBuilder.Build(
      buffer, buildings, grid);
    return new MapAnalyzedBlockedMask(
      grid.Columns, grid.Rows, grid.TileSize, blocked);
  }

  private static ObstacleSegmentSpatialIndex BuildSpatialIndex(
    ObstacleSegment[] obstacles,
    Texture2D baseMap)
  {
    int cell = NewcomerVillagePlayerPhysicsConfig.SegmentSpatialCellSize;
    return ObstacleSegmentSpatialIndex.Build(
      obstacles, baseMap.Width, baseMap.Height, cell);
  }
}
