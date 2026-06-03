using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 从阻挡掩码提取行走边界线段（网格尺寸与掩码一致）。
/// </summary>
public static class MapAnalyzedWalkabilityBoundaryBuilder
{
  /// <summary>
  /// 分析并输出边界线段。
  /// </summary>
  /// <param name="baseMap">村落地图。</param>
  /// <param name="collisionMap">碰撞底图。</param>
  /// <param name="buildSprites">建筑精灵表。</param>
  /// <param name="chestTexture">宝箱纹理。</param>
  /// <returns>边界线段数组。</returns>
  public static WalkabilityBoundarySegment[] Build(
    Texture2D baseMap,
    Texture2D collisionMap,
    Texture2D buildSprites,
    Texture2D chestTexture)
  {
    var mask = MapAnalyzedBlockedMaskBuilder.Build(
      baseMap, collisionMap, buildSprites, chestTexture);
    return BuildFromMask(mask);
  }

  /// <summary>
  /// 由已有阻挡掩码提取边界线段（完整遍历 mask 列/行）。
  /// </summary>
  /// <param name="mask">阻挡掩码（含 TileSize，如 4px）。</param>
  /// <returns>边界线段数组。</returns>
  public static WalkabilityBoundarySegment[] BuildFromMask(
    MapAnalyzedBlockedMask mask)
  {
    var grid = MapWalkabilityGridFromMaskBuilder.Build(mask);
    var walkable = BuildWalkableMask(mask);
    var raw = CollectRawEdges(grid, mask.Blocked, walkable);
    var merged = MapBoundarySegmentMerger.Merge(raw, grid.TileSize);
    return MapBoundaryShortSegmentFilter.Filter(merged);
  }

  private static bool[,] BuildWalkableMask(MapAnalyzedBlockedMask mask)
  {
    return MapWalkableMaskFromBlockedBuilder.Build(
      mask.Blocked,
      mask.Rows,
      mask.Columns);
  }

  private static List<WalkabilityBoundarySegment> CollectRawEdges(
    MapWalkabilityGrid grid,
    bool[,] blocked,
    bool[,] walkable)
  {
    var raw = new List<WalkabilityBoundarySegment>();
    raw.AddRange(MapBoundaryHorizontalEdgeExtractor.Extract(grid, blocked, walkable));
    raw.AddRange(MapBoundaryVerticalEdgeExtractor.Extract(grid, blocked, walkable));
    return raw;
  }
}
