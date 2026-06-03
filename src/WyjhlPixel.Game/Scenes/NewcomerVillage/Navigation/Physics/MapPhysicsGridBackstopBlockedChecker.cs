using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 移动兜底用的 4px 网格阻挡判定（可仅检圆心，减轻空气墙）。
/// </summary>
public static class MapPhysicsGridBackstopBlockedChecker
{
  /// <summary>
  /// 候选脚底是否应被网格回退。
  /// </summary>
  /// <param name="feetBottomCenter">候选脚底。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>是否阻挡。</returns>
  public static bool IsBlocked(
    Vector2 feetBottomCenter,
    MapPhysicsCollisionWorld world)
  {
    if (NewcomerVillagePlayerPhysicsConfig.GridBackstopCenterOnly)
      return IsCenterBlocked(feetBottomCenter, world);
    return MapPhysicsFeetAndCenterBlockedChecker.IsBlocked(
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
