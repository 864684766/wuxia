using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 圆形碰撞体：底边锚点与圆心互转（可配置半径与圆心 Y 偏移）。
/// </summary>
public static class MapCircleFeetCollider
{
  /// <summary>
  /// 由底边中心求圆心。
  /// </summary>
  public static Vector2 CenterFromFeet(
    Vector2 feetBottomCenter,
    float radius,
    float centerOffsetY)
  {
    _ = radius;
    return new Vector2(feetBottomCenter.X, feetBottomCenter.Y + centerOffsetY);
  }

  /// <summary>
  /// 由圆心求底边中心。
  /// </summary>
  public static Vector2 FeetFromCenter(Vector2 center, float centerOffsetY)
  {
    return new Vector2(center.X, center.Y - centerOffsetY);
  }
}
