using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 主角圆形碰撞体：底边锚点与圆心互转。
/// </summary>
public static class PlayerCircleCollider
{
  /// <summary>碰撞半径。</summary>
  public static float Radius => NewcomerVillagePlayerPhysicsConfig.CircleRadius;

  /// <summary>
  /// 由底边中心求圆心。
  /// </summary>
  /// <param name="feetBottomCenter">精灵底边中心。</param>
  /// <returns>圆心世界坐标。</returns>
  public static Vector2 CenterFromFeet(Vector2 feetBottomCenter)
  {
    return MapCircleFeetCollider.CenterFromFeet(
      feetBottomCenter, Radius, NewcomerVillagePlayerPhysicsConfig.CircleCenterOffsetY);
  }

  /// <summary>
  /// 由圆心求底边中心。
  /// </summary>
  /// <param name="center">圆心。</param>
  /// <returns>底边中心。</returns>
  public static Vector2 FeetFromCenter(Vector2 center)
  {
    return MapCircleFeetCollider.FeetFromCenter(
      center, NewcomerVillagePlayerPhysicsConfig.CircleCenterOffsetY);
  }
}
