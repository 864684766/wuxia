using System.Collections.Generic;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 过滤长度过短的边界线段。
/// </summary>
public static class MapBoundaryShortSegmentFilter
{
  /// <summary>
  /// 移除低于最小长度的线段。
  /// </summary>
  /// <param name="segments">输入线段。</param>
  /// <returns>过滤后的线段。</returns>
  public static WalkabilityBoundarySegment[] Filter(
    WalkabilityBoundarySegment[] segments)
  {
    var list = new List<WalkabilityBoundarySegment>();
    float minLen = MapAnalysisConfig.MinSegmentLength;
    foreach (var seg in segments)
    {
      if (Vector2.Distance(seg.Start, seg.End) >= minLen)
        list.Add(seg);
    }
    return list.ToArray();
  }
}
