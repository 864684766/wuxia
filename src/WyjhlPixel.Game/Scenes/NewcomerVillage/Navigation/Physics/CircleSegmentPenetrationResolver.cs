using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 判定圆与线段是否穿透并计算推回法线与深度。
/// </summary>
public static class CircleSegmentPenetrationResolver
{
  /// <summary>
  /// 尝试获取穿透信息。
  /// </summary>
  /// <param name="center">圆心。</param>
  /// <param name="radius">半径。</param>
  /// <param name="segment">障碍线段。</param>
  /// <param name="pushNormal">推回方向（由墙指向圆心）。</param>
  /// <param name="depth">穿透深度。</param>
  /// <returns>是否穿透。</returns>
  public static bool TryResolve(
    Vector2 center,
    float radius,
    ObstacleSegment segment,
    out Vector2 pushNormal,
    out float depth)
  {
    CircleSegmentClosestPointSolver.Solve(
      center, segment.Start, segment.End,
      out var closest, out float dist);
    if (dist >= radius)
    {
      pushNormal = Vector2.Zero;
      depth = 0f;
      return false;
    }
    pushNormal = ResolvePushNormal(center, closest, segment.Normal);
    depth = radius - dist;
    return true;
  }

  private static Vector2 ResolvePushNormal(
    Vector2 center,
    Vector2 closest,
    Vector2 segmentNormal)
  {
    var diff = center - closest;
    if (diff.LengthSquared() < 1e-4f)
      return segmentNormal;
    return Vector2.Normalize(diff);
  }
}
