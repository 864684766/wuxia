using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 将主角底边中心限制在地图范围内。
/// </summary>
public static class MapPhysicsWorldBoundsClamp
{
  /// <summary>
  /// 夹紧底边中心。
  /// </summary>
  /// <param name="feet">底边中心。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>夹紧后坐标。</returns>
  public static Vector2 ClampFeet(
    Vector2 feet,
    MapPhysicsCollisionWorld world)
  {
    float margin = NewcomerVillagePlayerConfig.MapEdgeMargin;
    float r = PlayerCircleCollider.Radius;
    float minX = margin + r;
    float minY = margin + r;
    float maxX = world.MapWidth - margin - r;
    float maxY = world.MapHeight - margin - r;
    float x = MathHelper.Clamp(feet.X, minX, maxX);
    float y = MathHelper.Clamp(feet.Y, minY, maxY);
    return new Vector2(x, y);
  }
}
