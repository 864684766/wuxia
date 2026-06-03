using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 将单条线段登记到空间索引桶。
/// </summary>
public static class ObstacleSegmentSpatialIndexFiller
{
  /// <summary>
  /// 线段写入覆盖到的全部桶。
  /// </summary>
  /// <param name="buckets">桶数组。</param>
  /// <param name="segment">线段。</param>
  /// <param name="segmentIndex">线段索引。</param>
  /// <param name="cellSize">桶边长。</param>
  /// <param name="cols">列数。</param>
  public static void AddSegment(
    List<int>[] buckets,
    ObstacleSegment segment,
    int segmentIndex,
    int cellSize,
    int cols)
  {
    var min = Vector2.Min(segment.Start, segment.End);
    var max = Vector2.Max(segment.Start, segment.End);
    int x0 = (int)(min.X / cellSize);
    int x1 = (int)(max.X / cellSize);
    int y0 = (int)(min.Y / cellSize);
    int y1 = (int)(max.Y / cellSize);
    for (int cy = y0; cy <= y1; cy++)
    {
      for (int cx = x0; cx <= x1; cx++)
        buckets[cy * cols + cx].Add(segmentIndex);
    }
  }
}
