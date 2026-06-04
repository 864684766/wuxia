using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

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
    return TryMoveFeet(
      feetBottomCenter,
      delta,
      world,
      PlayerCircleCollider.Radius,
      NewcomerVillagePlayerPhysicsConfig.CircleCenterOffsetY);
  }

  /// <summary>
  /// 尝试移动底边中心（可配置圆形碰撞体，供行走 NPC 等复用）。
  /// </summary>
  public static Vector2 TryMoveFeet(
    Vector2 feetBottomCenter,
    Vector2 delta,
    MapPhysicsCollisionWorld world,
    float circleRadius,
    float circleCenterOffsetY)
  {
    var safeCenter = MapCircleFeetCollider.CenterFromFeet(
      feetBottomCenter, circleRadius, circleCenterOffsetY);
    var candidate = ApplyDeltaWithSlide(safeCenter, delta, world, circleRadius);
    var finalCenter = ApplyGridBackstop(safeCenter, candidate, world, circleRadius, circleCenterOffsetY);
    return MapCircleFeetCollider.FeetFromCenter(finalCenter, circleCenterOffsetY);
  }

  private static Vector2 ApplyDeltaWithSlide(
    Vector2 center,
    Vector2 delta,
    MapPhysicsCollisionWorld world,
    float radius)
  {
    return CircleObstacleCombinedDeltaSlideSolver.Resolve(
      center, delta, radius, world);
  }

  private static Vector2 ApplyGridBackstop(
    Vector2 previousSafeCenter,
    Vector2 candidateCenter,
    MapPhysicsCollisionWorld world,
    float radius,
    float centerOffsetY)
  {
    _ = radius;
    _ = centerOffsetY;
    return CircleObstacleMovementBackstopResolver.Resolve(
      previousSafeCenter, candidateCenter, world);
  }
}
