using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 圆形碰撞移动：滑墙/MTV + 4px 网格兜底防隧穿。
/// </summary>
public static class CircleObstacleMovementSolver
{
  /// <summary>
  /// 尝试移动底边中心并返回合法位置。
  /// </summary>
  /// <param name="feetBottomCenter">当前底边中心。</param>
  /// <param name="delta">本帧完整位移。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>移动后底边中心。</returns>
  public static Vector2 TryMoveFeet(
    Vector2 feetBottomCenter,
    Vector2 delta,
    MapPhysicsCollisionWorld world)
  {
    var safeCenter = PlayerCircleCollider.CenterFromFeet(feetBottomCenter);
    var candidate = ApplyDeltaWithSlide(safeCenter, delta, world);
    var finalCenter = ApplyGridBackstop(safeCenter, candidate, world);
    return PlayerCircleCollider.FeetFromCenter(finalCenter);
  }

  private static Vector2 ApplyDeltaWithSlide(
    Vector2 center,
    Vector2 delta,
    MapPhysicsCollisionWorld world)
  {
    float r = PlayerCircleCollider.Radius;
    return CircleObstacleCombinedDeltaSlideSolver.Resolve(
      center, delta, r, world);
  }

  private static Vector2 ApplyGridBackstop(
    Vector2 previousSafeCenter,
    Vector2 candidateCenter,
    MapPhysicsCollisionWorld world)
  {
    return CircleObstacleMovementBackstopResolver.Resolve(
      previousSafeCenter, candidateCenter, world);
  }
}
