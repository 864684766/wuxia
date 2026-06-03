using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 检测圆心是否与任意障碍线段穿透。
/// </summary>
public static class CircleObstacleOverlapChecker
{
  private static readonly List<int> _queryBuffer = new(64);

  /// <summary>
  /// 是否存在穿透。
  /// </summary>
  /// <param name="center">圆心。</param>
  /// <param name="radius">半径。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>是否重叠。</returns>
  public static bool AnyOverlap(
    Vector2 center,
    float radius,
    MapPhysicsCollisionWorld world)
  {
    _queryBuffer.Clear();
    world.SpatialIndex.Query(
      center, radius, world.Segments, _queryBuffer);
    foreach (int idx in _queryBuffer)
    {
      if (CircleSegmentPenetrationResolver.TryResolve(
            center, radius, world.Segments[idx],
            out _, out _))
        return true;
    }
    return false;
  }
}
