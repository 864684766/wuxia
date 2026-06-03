using System;
using System.Collections.Generic;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 由 VillageBaseMap_Collision.png 像素黑白交界直接生成世界边界线段。
/// </summary>
public static class MapCollisionBitmapBoundarySegmentBuilder
{
  /// <summary>
  /// 从碰撞底图像素缓存构建边界线段。
  /// </summary>
  /// <param name="buffer">碰撞 PNG 像素缓存。</param>
  /// <returns>合并并过滤后的线段。</returns>
  public static WalkabilityBoundarySegment[] Build(
    MapCollisionPixelBuffer buffer)
  {
    var raw = CollectRawEdges(buffer);
    raw = MapForcedWalkableBoundarySegmentFilter.Filter(raw);
    int mergeStep = ResolveMergeStep(buffer);
    var merged = MapBoundarySegmentMerger.Merge(raw, mergeStep);
    return MapBoundaryShortSegmentFilter.Filter(merged);
  }

  private static List<WalkabilityBoundarySegment> CollectRawEdges(
    MapCollisionPixelBuffer buffer)
  {
    var raw = new List<WalkabilityBoundarySegment>();
    raw.AddRange(MapCollisionBitmapHorizontalEdgeExtractor.Extract(buffer));
    raw.AddRange(MapCollisionBitmapVerticalEdgeExtractor.Extract(buffer));
    return raw;
  }

  private static int ResolveMergeStep(MapCollisionPixelBuffer buffer)
  {
    float scale = buffer.BaseMapWidth / (float)buffer.CollisionWidth;
    return Math.Max(1, (int)Math.Ceiling(scale));
  }
}
