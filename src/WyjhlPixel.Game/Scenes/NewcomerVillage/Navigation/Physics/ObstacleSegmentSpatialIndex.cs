using System.Collections.Generic;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 障碍线段均匀网格空间索引（粗筛附近线段）。
/// </summary>
public sealed class ObstacleSegmentSpatialIndex
{
  private readonly int _cellSize;
  private readonly int _cols;
  private readonly int _rows;
  private readonly List<int>[] _buckets;

  /// <summary>
  /// 构建空间索引。
  /// </summary>
  /// <param name="segments">线段数组。</param>
  /// <param name="mapWidth">地图宽。</param>
  /// <param name="mapHeight">地图高。</param>
  /// <param name="cellSize">桶边长。</param>
  /// <returns>索引实例。</returns>
  public static ObstacleSegmentSpatialIndex Build(
    ObstacleSegment[] segments,
    int mapWidth,
    int mapHeight,
    int cellSize)
  {
    int cols = mapWidth / cellSize + 1;
    int rows = mapHeight / cellSize + 1;
    var buckets = CreateBuckets(cols * rows);
    FillBuckets(buckets, segments, cellSize, cols);
    return new ObstacleSegmentSpatialIndex(cellSize, cols, rows, buckets);
  }

  private ObstacleSegmentSpatialIndex(
    int cellSize,
    int cols,
    int rows,
    List<int>[] buckets)
  {
    _cellSize = cellSize;
    _cols = cols;
    _rows = rows;
    _buckets = buckets;
  }

  /// <summary>
  /// 查询圆心附近可能相交的线段索引。
  /// </summary>
  /// <param name="center">圆心。</param>
  /// <param name="radius">半径。</param>
  /// <param name="segments">线段数组。</param>
  /// <param name="output">输出索引列表（调用方清空）。</param>
  public void Query(
    Vector2 center,
    float radius,
    ObstacleSegment[] segments,
    List<int> output)
  {
    AppendCellsInRadius(center, radius, output);
  }

  private void AppendCellsInRadius(
    Vector2 center,
    float radius,
    List<int> output)
  {
    int minCx = CellX(center.X - radius);
    int maxCx = CellX(center.X + radius);
    int minCy = CellY(center.Y - radius);
    int maxCy = CellY(center.Y + radius);
    for (int cy = minCy; cy <= maxCy; cy++)
    {
      for (int cx = minCx; cx <= maxCx; cx++)
        AppendBucket(cx, cy, output);
    }
  }

  private void AppendBucket(int cx, int cy, List<int> output)
  {
    if (cx < 0 || cy < 0 || cx >= _cols || cy >= _rows)
      return;
    var bucket = _buckets[cy * _cols + cx];
    for (int i = 0; i < bucket.Count; i++)
      output.Add(bucket[i]);
  }

  private int CellX(float x) => (int)(x / _cellSize);
  private int CellY(float y) => (int)(y / _cellSize);

  private static List<int>[] CreateBuckets(int count)
  {
    var arr = new List<int>[count];
    for (int i = 0; i < count; i++)
      arr[i] = new List<int>(4);
    return arr;
  }

  private static void FillBuckets(
    List<int>[] buckets,
    ObstacleSegment[] segments,
    int cellSize,
    int cols)
  {
    for (int i = 0; i < segments.Length; i++)
      ObstacleSegmentSpatialIndexFiller.AddSegment(
        buckets, segments[i], i, cellSize, cols);
  }
}
