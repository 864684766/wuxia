using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 求圆心到线段的最短距离及最近点。
/// </summary>
public static class CircleSegmentClosestPointSolver
{
  /// <summary>
  /// 计算圆心到线段的最近点与距离。
  /// </summary>
  /// <param name="center">圆心。</param>
  /// <param name="start">线段起点。</param>
  /// <param name="end">线段终点。</param>
  /// <param name="closest">最近点。</param>
  /// <param name="distance">距离。</param>
  public static void Solve(
    Vector2 center,
    Vector2 start,
    Vector2 end,
    out Vector2 closest,
    out float distance)
  {
    var ab = end - start;
    float t = ProjectParameter(center, start, ab);
    closest = start + ab * t;
    distance = Vector2.Distance(center, closest);
  }

  private static float ProjectParameter(
    Vector2 center,
    Vector2 start,
    Vector2 ab)
  {
    float lenSq = ab.LengthSquared();
    if (lenSq < 1e-6f)
      return 0f;
    float t = Vector2.Dot(center - start, ab) / lenSq;
    return MathHelper.Clamp(t, 0f, 1f);
  }
}
