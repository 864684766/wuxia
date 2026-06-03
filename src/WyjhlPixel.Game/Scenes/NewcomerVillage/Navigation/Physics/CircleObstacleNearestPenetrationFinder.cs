using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 查找圆心最近穿透的障碍线段及推回法线。
/// </summary>
public static class CircleObstacleNearestPenetrationFinder
{
  private static readonly List<int> _queryBuffer = new(64);

  /// <summary>
  /// 尝试找到最大穿透深度的线段法线。
  /// </summary>
  /// <param name="center">圆心。</param>
  /// <param name="radius">半径。</param>
  /// <param name="world">物理世界。</param>
  /// <param name="pushNormal">推回法线。</param>
  /// <returns>是否找到穿透。</returns>
  public static bool TryFind(
    Vector2 center,
    float radius,
    MapPhysicsCollisionWorld world,
    out Vector2 pushNormal)
  {
    pushNormal = Vector2.Zero;
    _queryBuffer.Clear();
    world.SpatialIndex.Query(
      center, radius, world.Segments, _queryBuffer);
    float bestDepth = 0f;
    foreach (int idx in _queryBuffer)
    {
      if (!CircleSegmentPenetrationResolver.TryResolve(
            center, radius, world.Segments[idx],
            out var n, out float depth))
        continue;
      if (depth <= bestDepth)
        continue;
      bestDepth = depth;
      pushNormal = n;
    }
    return bestDepth > 0f;
  }
}
