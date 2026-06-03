using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 在多个滑墙候选圆心中选取最接近输入方向的结果。
/// </summary>
public static class CircleObstacleSlideCandidatePicker
{
  /// <summary>
  /// 选取沿 delta 实际位移更大的候选。
  /// </summary>
  /// <param name="start">起始圆心。</param>
  /// <param name="delta">期望位移。</param>
  /// <param name="first">候选一。</param>
  /// <param name="second">候选二。</param>
  /// <returns>更优圆心。</returns>
  public static Vector2 PickBest(
    Vector2 start,
    Vector2 delta,
    Vector2 first,
    Vector2 second)
  {
    float a = ScoreAlongDelta(start, delta, first);
    float b = ScoreAlongDelta(start, delta, second);
    return a >= b ? first : second;
  }

  private static float ScoreAlongDelta(
    Vector2 start,
    Vector2 delta,
    Vector2 candidate)
  {
    if (delta == Vector2.Zero)
      return candidate.LengthSquared();
    var moved = candidate - start;
    return Vector2.Dot(moved, Vector2.Normalize(delta));
  }
}
