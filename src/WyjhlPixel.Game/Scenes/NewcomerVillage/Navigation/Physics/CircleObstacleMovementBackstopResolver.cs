using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 移动后网格阻挡兜底（可部分保留滑墙位移）。
/// </summary>
public static class CircleObstacleMovementBackstopResolver
{
  /// <summary>
  /// 校验候选圆心，阻挡区内则回退或保留单轴。
  /// </summary>
  /// <param name="previousSafeCenter">移动前安全圆心。</param>
  /// <param name="candidateCenter">MTV/滑墙后候选圆心。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>本帧最终圆心。</returns>
  public static Vector2 Resolve(
    Vector2 previousSafeCenter,
    Vector2 candidateCenter,
    MapPhysicsCollisionWorld world)
  {
    if (NewcomerVillagePlayerPhysicsConfig.GridBackstopKeepPartialSlide)
    {
      return CircleObstacleMovementBackstopPartialKeeper.Resolve(
        previousSafeCenter, candidateCenter, world);
    }
    return ResolveFullRevert(previousSafeCenter, candidateCenter, world);
  }

  private static Vector2 ResolveFullRevert(
    Vector2 previousSafeCenter,
    Vector2 candidateCenter,
    MapPhysicsCollisionWorld world)
  {
    var feet = PlayerCircleCollider.FeetFromCenter(candidateCenter);
    if (!MapPhysicsGridBackstopBlockedChecker.IsBlocked(feet, world))
      return candidateCenter;
    return previousSafeCenter;
  }
}
