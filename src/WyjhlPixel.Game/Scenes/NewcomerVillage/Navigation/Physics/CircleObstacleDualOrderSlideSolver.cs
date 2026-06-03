using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 双序分离轴滑墙：XY 与 YX 各算一次，取沿输入方向位移更大者。
/// </summary>
public static class CircleObstacleDualOrderSlideSolver
{
  /// <summary>
  /// 解析滑墙后圆心。
  /// </summary>
  /// <param name="center">起始圆心。</param>
  /// <param name="delta">位移。</param>
  /// <param name="radius">半径。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>圆心。</returns>
  public static Vector2 Resolve(
    Vector2 center,
    Vector2 delta,
    float radius,
    MapPhysicsCollisionWorld world)
  {
    var xy = CircleObstacleAxisSeparatedSlideSolver.Resolve(
      center, delta, radius, world);
    var yx = ResolveYxFirst(center, delta, radius, world);
    return CircleObstacleSlideCandidatePicker.PickBest(center, delta, xy, yx);
  }

  private static Vector2 ResolveYxFirst(
    Vector2 center,
    Vector2 delta,
    float radius,
    MapPhysicsCollisionWorld world)
  {
    var afterY = CircleObstacleAxisSeparatedSlideSolver.ResolveAxis(
      center, 0f, delta.Y, radius, world);
    return CircleObstacleAxisSeparatedSlideSolver.ResolveAxis(
      afterY, delta.X, 0f, radius, world);
  }
}
