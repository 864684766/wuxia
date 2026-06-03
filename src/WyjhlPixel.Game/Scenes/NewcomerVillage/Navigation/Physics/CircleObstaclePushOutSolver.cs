using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 迭代 MTV：每轮仅按最大穿透深度推回，直至无重叠。
/// </summary>
public static class CircleObstaclePushOutSolver
{
  /// <summary>
  /// 将圆心推回至无穿透（或达到迭代上限）。
  /// </summary>
  /// <param name="center">圆心。</param>
  /// <param name="radius">半径。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>修正后圆心。</returns>
  public static Vector2 Resolve(
    Vector2 center,
    float radius,
    MapPhysicsCollisionWorld world)
  {
    int maxIter = NewcomerVillagePlayerPhysicsConfig.MaxPushIterations;
    for (int iter = 0; iter < maxIter; iter++)
    {
      if (!TryApplyMtvStep(center, radius, world, out center))
        break;
    }
    return center;
  }

  private static bool TryApplyMtvStep(
    Vector2 center,
    float radius,
    MapPhysicsCollisionWorld world,
    out Vector2 newCenter)
  {
    newCenter = center;
    if (!CircleObstacleMaxPenetrationFinder.TryFind(
          center, radius, world, out var n, out float depth))
      return false;
    newCenter = center + n * depth;
    return true;
  }
}
