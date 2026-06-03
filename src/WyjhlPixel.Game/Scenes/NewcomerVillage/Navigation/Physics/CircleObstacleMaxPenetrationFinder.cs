using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 在附近障碍线段中查找最大穿透深度（用于 MTV 单次推回）。
/// </summary>
public static class CircleObstacleMaxPenetrationFinder
{
  private static readonly List<int> _queryBuffer = new(64);

  /// <summary>
  /// 尝试获取最大穿透的推回法线与深度。
  /// </summary>
  /// <param name="center">圆心。</param>
  /// <param name="radius">半径。</param>
  /// <param name="world">物理世界。</param>
  /// <param name="pushNormal">由墙指向圆心的单位法线。</param>
  /// <param name="depth">穿透深度。</param>
  /// <returns>是否存在穿透。</returns>
  public static bool TryFind(
    Vector2 center,
    float radius,
    MapPhysicsCollisionWorld world,
    out Vector2 pushNormal,
    out float depth)
  {
    pushNormal = Vector2.Zero;
    depth = 0f;
    _queryBuffer.Clear();
    world.SpatialIndex.Query(
      center, radius, world.Segments, _queryBuffer);
    return TryFindInCandidates(
      center, radius, world, _queryBuffer, out pushNormal, out depth);
  }

  private static bool TryFindInCandidates(
    Vector2 center,
    float radius,
    MapPhysicsCollisionWorld world,
    List<int> indices,
    out Vector2 pushNormal,
    out float depth)
  {
    pushNormal = Vector2.Zero;
    depth = 0f;
    foreach (int idx in indices)
    {
      if (!TryUpdateBest(
            center, radius, world.Segments[idx],
            ref pushNormal, ref depth))
        continue;
    }
    return depth > 0f;
  }

  private static bool TryUpdateBest(
    Vector2 center,
    float radius,
    ObstacleSegment segment,
    ref Vector2 bestNormal,
    ref float bestDepth)
  {
    if (!CircleSegmentPenetrationResolver.TryResolve(
          center, radius, segment, out var n, out float d))
      return false;
    if (d <= bestDepth)
      return false;
    bestDepth = d;
    bestNormal = n;
    return true;
  }
}
