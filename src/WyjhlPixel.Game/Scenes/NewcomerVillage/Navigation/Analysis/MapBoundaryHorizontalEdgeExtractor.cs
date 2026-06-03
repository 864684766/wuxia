using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 提取阻挡格与可行走格之间的水平交界边。
/// </summary>
public static class MapBoundaryHorizontalEdgeExtractor
{
  /// <summary>
  /// 收集全部水平边界边。
  /// </summary>
  /// <param name="grid">分析网格。</param>
  /// <param name="blocked">阻挡掩码。</param>
  /// <param name="walkable">可行走掩码。</param>
  /// <returns>原始线段列表。</returns>
  public static List<WalkabilityBoundarySegment> Extract(
    MapWalkabilityGrid grid,
    bool[,] blocked,
    bool[,] walkable)
  {
    var list = new List<WalkabilityBoundarySegment>();
    for (int ty = 0; ty < grid.Rows - 1; ty++)
    {
      for (int tx = 0; tx < grid.Columns; tx++)
      {
        AppendEdge(list, grid, blocked, walkable, tx, ty);
      }
    }
    return list;
  }

  private static void AppendEdge(
    List<WalkabilityBoundarySegment> list,
    MapWalkabilityGrid grid,
    bool[,] blocked,
    bool[,] walkable,
    int tileX,
    int tileY)
  {
    bool topBlocked = blocked[tileY, tileX];
    bool bottomWalk = walkable[tileY + 1, tileX];
    if (topBlocked && bottomWalk)
      AddSegment(list, grid, tileX, tileY, true);
    bool topWalk = walkable[tileY, tileX];
    bool bottomBlocked = blocked[tileY + 1, tileX];
    if (topWalk && bottomBlocked)
      AddSegment(list, grid, tileX, tileY, false);
  }

  private static void AddSegment(
    List<WalkabilityBoundarySegment> list,
    MapWalkabilityGrid grid,
    int tileX,
    int tileY,
    bool walkableAbove)
  {
    float y = (tileY + 1) * grid.TileSize;
    float x0 = tileX * grid.TileSize;
    float x1 = x0 + grid.TileSize;
    list.Add(new WalkabilityBoundarySegment(
      new Vector2(x0, y),
      new Vector2(x1, y),
      walkableAbove));
  }
}
