using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 将速度投影到墙面切向，实现沿墙滑动。
/// </summary>
public static class CircleObstacleSlideVelocityProjector
{
  /// <summary>
  /// 移除速度在墙法线方向的分量（法线由墙指向圆心）。
  /// </summary>
  /// <param name="velocity">原速度。</param>
  /// <param name="wallToCenterNormal">由墙指向圆心的单位法线。</param>
  /// <returns>滑动后速度。</returns>
  public static Vector2 Project(
    Vector2 velocity,
    Vector2 wallToCenterNormal)
  {
    float dot = Vector2.Dot(velocity, wallToCenterNormal);
    if (dot >= 0f)
      return velocity;
    return velocity - wallToCenterNormal * dot;
  }
}
