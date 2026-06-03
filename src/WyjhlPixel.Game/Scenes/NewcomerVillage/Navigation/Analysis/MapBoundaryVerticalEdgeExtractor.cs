using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 提取阻挡格与可行走格之间的垂直交界边。
/// </summary>
public static class MapBoundaryVerticalEdgeExtractor
{
  /// <summary>
  /// 收集全部垂直边界边。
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
    for (int ty = 0; ty < grid.Rows; ty++)
    {
      for (int tx = 0; tx < grid.Columns - 1; tx++)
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
    bool leftBlocked = blocked[tileY, tileX];
    bool rightWalk = walkable[tileY, tileX + 1];
    if (leftBlocked && rightWalk)
      AddSegment(list, grid, tileX, tileY, true);
    bool leftWalk = walkable[tileY, tileX];
    bool rightBlocked = blocked[tileY, tileX + 1];
    if (leftWalk && rightBlocked)
      AddSegment(list, grid, tileX, tileY, false);
  }

  private static void AddSegment(
    List<WalkabilityBoundarySegment> list,
    MapWalkabilityGrid grid,
    int tileX,
    int tileY,
    bool walkableLeft)
  {
    float x = (tileX + 1) * grid.TileSize;
    float y0 = tileY * grid.TileSize;
    float y1 = y0 + grid.TileSize;
    list.Add(new WalkabilityBoundarySegment(
      new Vector2(x, y0),
      new Vector2(x, y1),
      walkableLeft));
  }
}
