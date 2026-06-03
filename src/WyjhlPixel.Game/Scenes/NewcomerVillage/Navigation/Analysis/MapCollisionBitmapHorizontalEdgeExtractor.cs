using System.Collections.Generic;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 扫描碰撞底图水平相邻像素，提取黑白交界线段。
/// </summary>
public static class MapCollisionBitmapHorizontalEdgeExtractor
{
  /// <summary>
  /// 提取全部水平交界边（世界坐标）。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <returns>边界线段列表。</returns>
  public static List<WalkabilityBoundarySegment> Extract(
    MapCollisionPixelBuffer buffer)
  {
    var list = new List<WalkabilityBoundarySegment>();
    int w = buffer.CollisionWidth;
    int h = buffer.CollisionHeight;
    for (int py = 0; py < h - 1; py++)
    {
      for (int px = 0; px < w; px++)
      {
        AppendIfEdge(list, buffer, px, py);
      }
    }
    return list;
  }

  private static void AppendIfEdge(
    List<WalkabilityBoundarySegment> list,
    MapCollisionPixelBuffer buffer,
    int px,
    int py)
  {
    bool topWalk = MapCollisionBitmapPixelWalkableChecker.IsWalkable(
      buffer, px, py);
    bool bottomWalk = MapCollisionBitmapPixelWalkableChecker.IsWalkable(
      buffer, px, py + 1);
    if (topWalk == bottomWalk)
      return;
    AddSegment(list, buffer, px, py, topWalk);
  }

  private static void AddSegment(
    List<WalkabilityBoundarySegment> list,
    MapCollisionPixelBuffer buffer,
    int px,
    int py,
    bool walkableAbove)
  {
    float y = MapCollisionBitmapToWorldCoordMapper.MapPixelBottomY(buffer, py);
    float x0 = MapCollisionBitmapToWorldCoordMapper.MapPixelLeftX(buffer, px);
    float x1 = MapCollisionBitmapToWorldCoordMapper.MapPixelRightX(buffer, px);
    list.Add(new WalkabilityBoundarySegment(
      new Vector2(x0, y),
      new Vector2(x1, y),
      walkableAbove));
  }
}
