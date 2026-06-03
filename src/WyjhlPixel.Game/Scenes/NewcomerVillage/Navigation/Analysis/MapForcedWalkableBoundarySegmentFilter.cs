using System.Collections.Generic;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 过滤强制可走补丁内部的碰撞边界线段。
/// </summary>
public static class MapForcedWalkableBoundarySegmentFilter
{
  /// <summary>
  /// 移除中点落在强制可走区域的线段。
  /// </summary>
  /// <param name="segments">原始线段。</param>
  /// <returns>过滤后的线段。</returns>
  public static List<WalkabilityBoundarySegment> Filter(
    List<WalkabilityBoundarySegment> segments)
  {
    var kept = new List<WalkabilityBoundarySegment>(segments.Count);
    foreach (var segment in segments)
      AppendIfOutsidePatch(kept, segment);
    return kept;
  }

  private static void AppendIfOutsidePatch(
    List<WalkabilityBoundarySegment> kept,
    WalkabilityBoundarySegment segment)
  {
    var midpoint = GetMidpoint(segment);
    if (MapForcedWalkablePatchChecker.IsForcedWalkable(midpoint.X, midpoint.Y))
      return;
    kept.Add(segment);
  }

  private static Vector2 GetMidpoint(WalkabilityBoundarySegment segment)
  {
    return (segment.Start + segment.End) * 0.5f;
  }
}
