using System.Collections.Generic;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 扫描碰撞底图垂直相邻像素，提取黑白交界线段。
/// </summary>
public static class MapCollisionBitmapVerticalEdgeExtractor
{
  /// <summary>
  /// 提取全部垂直交界边（世界坐标）。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <returns>边界线段列表。</returns>
  public static List<WalkabilityBoundarySegment> Extract(
    MapCollisionPixelBuffer buffer)
  {
    var list = new List<WalkabilityBoundarySegment>();
    int w = buffer.CollisionWidth;
    int h = buffer.CollisionHeight;
    for (int py = 0; py < h; py++)
    {
      for (int px = 0; px < w - 1; px++)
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
    bool leftWalk = MapCollisionBitmapPixelWalkableChecker.IsWalkable(
      buffer, px, py);
    bool rightWalk = MapCollisionBitmapPixelWalkableChecker.IsWalkable(
      buffer, px + 1, py);
    if (leftWalk == rightWalk)
      return;
    AddSegment(list, buffer, px, py, leftWalk);
  }

  private static void AddSegment(
    List<WalkabilityBoundarySegment> list,
    MapCollisionPixelBuffer buffer,
    int px,
    int py,
    bool walkableLeft)
  {
    float x = MapCollisionBitmapToWorldCoordMapper.MapPixelRightX(buffer, px);
    float y0 = MapCollisionBitmapToWorldCoordMapper.MapPixelTopY(buffer, py);
    float y1 = MapCollisionBitmapToWorldCoordMapper.MapPixelBottomY(buffer, py);
    list.Add(new WalkabilityBoundarySegment(
      new Vector2(x, y0),
      new Vector2(x, y1),
      walkableLeft));
  }
}
