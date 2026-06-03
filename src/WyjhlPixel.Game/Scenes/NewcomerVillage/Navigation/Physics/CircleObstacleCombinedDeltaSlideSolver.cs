using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 按配置选择双序滑墙、单序滑墙或整向量 MTV。
/// </summary>
public static class CircleObstacleCombinedDeltaSlideSolver
{
  /// <summary>
  /// 解析移动后圆心。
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
    if (!NewcomerVillagePlayerPhysicsConfig.EnableWallSliding)
      return CircleObstaclePushOutSolver.Resolve(center + delta, radius, world);
    if (NewcomerVillagePlayerPhysicsConfig.UseDualOrderWallSlide)
      return CircleObstacleDualOrderSlideSolver.Resolve(
        center, delta, radius, world);
    return CircleObstacleAxisSeparatedSlideSolver.Resolve(
      center, delta, radius, world);
  }
}
