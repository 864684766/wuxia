using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 分离轴滑墙：先 X 后 Y 分步移动 + MTV，斜向贴墙时可沿切向滑动。
/// </summary>
public static class CircleObstacleAxisSeparatedSlideSolver
{
  /// <summary>
  /// 将圆心移动至合法位置（滑墙）。
  /// </summary>
  /// <param name="center">起始圆心。</param>
  /// <param name="delta">位移。</param>
  /// <param name="radius">半径。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>移动后圆心。</returns>
  public static Vector2 Resolve(
    Vector2 center,
    Vector2 delta,
    float radius,
    MapPhysicsCollisionWorld world)
  {
    var afterX = ResolveAxis(center, delta.X, 0f, radius, world);
    return ResolveAxis(afterX, 0f, delta.Y, radius, world);
  }

  /// <summary>
  /// 单轴位移并 MTV 推回。
  /// </summary>
  /// <param name="center">圆心。</param>
  /// <param name="dx">X 位移。</param>
  /// <param name="dy">Y 位移。</param>
  /// <param name="radius">半径。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>圆心。</returns>
  public static Vector2 ResolveAxis(
    Vector2 center,
    float dx,
    float dy,
    float radius,
    MapPhysicsCollisionWorld world)
  {
    var step = new Vector2(dx, dy);
    if (step == Vector2.Zero)
      return center;
    return CircleObstaclePushOutSolver.Resolve(center + step, radius, world);
  }
}
