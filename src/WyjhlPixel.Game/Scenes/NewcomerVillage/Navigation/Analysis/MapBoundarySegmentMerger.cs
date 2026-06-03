using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 合并共线且相邻的边界线段，减少碎线。
/// </summary>
public static class MapBoundarySegmentMerger
{
  /// <summary>
  /// 合并全部线段。
  /// </summary>
  /// <param name="segments">原始线段。</param>
  /// <param name="tileSize">格子边长。</param>
  /// <returns>合并后的线段。</returns>
  public static WalkabilityBoundarySegment[] Merge(
    IReadOnlyList<WalkabilityBoundarySegment> segments,
    int tileSize)
  {
    var horizontals = new List<WalkabilityBoundarySegment>();
    var verticals = new List<WalkabilityBoundarySegment>();
    SplitByOrientation(segments, horizontals, verticals);
    var merged = new List<WalkabilityBoundarySegment>();
    merged.AddRange(MergeHorizontal(horizontals, tileSize));
    merged.AddRange(MergeVertical(verticals, tileSize));
    return merged.ToArray();
  }

  private static void SplitByOrientation(
    IReadOnlyList<WalkabilityBoundarySegment> segments,
    List<WalkabilityBoundarySegment> horizontals,
    List<WalkabilityBoundarySegment> verticals)
  {
    foreach (var seg in segments)
    {
      if (seg.Start.Y == seg.End.Y)
        horizontals.Add(seg);
      else
        verticals.Add(seg);
    }
  }

  private static List<WalkabilityBoundarySegment> MergeHorizontal(
    List<WalkabilityBoundarySegment> segments,
    int tileSize)
  {
    var output = new List<WalkabilityBoundarySegment>();
    var groups = GroupHorizontal(segments);
    foreach (var group in groups.Values)
      output.AddRange(MergeHorizontalGroup(group, tileSize));
    return output;
  }

  private static Dictionary<(float Y, bool WalkSide), List<WalkabilityBoundarySegment>>
    GroupHorizontal(List<WalkabilityBoundarySegment> segments)
  {
    var groups =
      new Dictionary<(float Y, bool WalkSide), List<WalkabilityBoundarySegment>>();
    foreach (var seg in segments)
    {
      var key = (seg.Start.Y, seg.IsWalkableSide);
      if (!groups.TryGetValue(key, out var list))
      {
        list = new List<WalkabilityBoundarySegment>();
        groups[key] = list;
      }
      list.Add(seg);
    }
    return groups;
  }

  private static IEnumerable<WalkabilityBoundarySegment> MergeHorizontalGroup(
    List<WalkabilityBoundarySegment> group,
    int tileSize)
  {
    group.Sort((a, b) => a.Start.X.CompareTo(b.Start.X));
    float y = group[0].Start.Y;
    bool walkSide = group[0].IsWalkableSide;
    float startX = group[0].Start.X;
    float endX = group[0].End.X;
    for (int i = 1; i < group.Count; i++)
    {
      var seg = group[i];
      if (seg.Start.X <= endX + tileSize)
      {
        endX = System.Math.Max(endX, seg.End.X);
        continue;
      }
      yield return new WalkabilityBoundarySegment(
        new Vector2(startX, y),
        new Vector2(endX, y),
        walkSide);
      startX = seg.Start.X;
      endX = seg.End.X;
    }
    yield return new WalkabilityBoundarySegment(
      new Vector2(startX, y),
      new Vector2(endX, y),
      walkSide);
  }

  private static List<WalkabilityBoundarySegment> MergeVertical(
    List<WalkabilityBoundarySegment> segments,
    int tileSize)
  {
    var output = new List<WalkabilityBoundarySegment>();
    var groups = GroupVertical(segments);
    foreach (var group in groups.Values)
      output.AddRange(MergeVerticalGroup(group, tileSize));
    return output;
  }

  private static Dictionary<(float X, bool WalkSide), List<WalkabilityBoundarySegment>>
    GroupVertical(List<WalkabilityBoundarySegment> segments)
  {
    var groups =
      new Dictionary<(float X, bool WalkSide), List<WalkabilityBoundarySegment>>();
    foreach (var seg in segments)
    {
      var key = (seg.Start.X, seg.IsWalkableSide);
      if (!groups.TryGetValue(key, out var list))
      {
        list = new List<WalkabilityBoundarySegment>();
        groups[key] = list;
      }
      list.Add(seg);
    }
    return groups;
  }

  private static IEnumerable<WalkabilityBoundarySegment> MergeVerticalGroup(
    List<WalkabilityBoundarySegment> group,
    int tileSize)
  {
    group.Sort((a, b) => a.Start.Y.CompareTo(b.Start.Y));
    float x = group[0].Start.X;
    bool walkSide = group[0].IsWalkableSide;
    float startY = group[0].Start.Y;
    float endY = group[0].End.Y;
    for (int i = 1; i < group.Count; i++)
    {
      var seg = group[i];
      if (seg.Start.Y <= endY + tileSize)
      {
        endY = System.Math.Max(endY, seg.End.Y);
        continue;
      }
      yield return new WalkabilityBoundarySegment(
        new Vector2(x, startY),
        new Vector2(x, endY),
        walkSide);
      startY = seg.Start.Y;
      endY = seg.End.Y;
    }
    yield return new WalkabilityBoundarySegment(
      new Vector2(x, startY),
      new Vector2(x, endY),
      walkSide);
  }
}
