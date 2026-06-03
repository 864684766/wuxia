using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 移动兜底：脚底与圆心任一落在 4px 阻挡格内则视为阻挡。
/// </summary>
public static class MapPhysicsFeetAndCenterBlockedChecker
{
  /// <summary>
  /// 底边中心或圆心是否落在阻挡区。
  /// </summary>
  /// <param name="feetBottomCenter">精灵底边中心。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>是否阻挡。</returns>
  public static bool IsBlocked(
    Vector2 feetBottomCenter,
    MapPhysicsCollisionWorld world)
  {
    if (IsFeetBlocked(feetBottomCenter, world))
      return true;
    return IsCenterBlocked(feetBottomCenter, world);
  }

  private static bool IsFeetBlocked(
    Vector2 feetBottomCenter,
    MapPhysicsCollisionWorld world)
  {
    return MapPhysicsWorldCenterBlockedChecker.IsBlocked(
      feetBottomCenter, world);
  }

  private static bool IsCenterBlocked(
    Vector2 feetBottomCenter,
    MapPhysicsCollisionWorld world)
  {
    var center = PlayerCircleCollider.CenterFromFeet(feetBottomCenter);
    return MapPhysicsWorldCenterBlockedChecker.IsBlocked(center, world);
  }
}
