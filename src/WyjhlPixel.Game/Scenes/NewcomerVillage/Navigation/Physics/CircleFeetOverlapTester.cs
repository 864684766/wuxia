using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 两圆形碰撞体（底边锚点）是否重叠。
/// </summary>
public static class CircleFeetOverlapTester
{
  /// <summary>
  /// 检测两脚底圆形是否相交。
  /// </summary>
  public static bool Overlaps(
    Vector2 feetA,
    float radiusA,
    float centerOffsetYA,
    Vector2 feetB,
    float radiusB,
    float centerOffsetYB)
  {
    var ca = MapCircleFeetCollider.CenterFromFeet(feetA, radiusA, centerOffsetYA);
    var cb = MapCircleFeetCollider.CenterFromFeet(feetB, radiusB, centerOffsetYB);
    float minDist = radiusA + radiusB;
    return Vector2.DistanceSquared(ca, cb) < minDist * minDist;
  }
}
