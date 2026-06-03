using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 网格兜底时尽量保留单轴滑墙位移，避免空气墙整帧回退。
/// </summary>
public static class CircleObstacleMovementBackstopPartialKeeper
{
  /// <summary>
  /// 校验候选；阻挡时尝试保留 X 或 Y 分量。
  /// </summary>
  /// <param name="previousCenter">移动前圆心。</param>
  /// <param name="candidateCenter">候选圆心。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>最终圆心。</returns>
  public static Vector2 Resolve(
    Vector2 previousCenter,
    Vector2 candidateCenter,
    MapPhysicsCollisionWorld world)
  {
    if (!IsBackstopBlocked(candidateCenter, world))
      return candidateCenter;
    var keepX = TryKeepAxis(previousCenter, candidateCenter, keepX: true, world);
    if (keepX.HasValue)
      return keepX.Value;
    var keepY = TryKeepAxis(previousCenter, candidateCenter, keepX: false, world);
    if (keepY.HasValue)
      return keepY.Value;
    return previousCenter;
  }

  private static bool IsBackstopBlocked(
    Vector2 center,
    MapPhysicsCollisionWorld world)
  {
    var feet = PlayerCircleCollider.FeetFromCenter(center);
    return MapPhysicsGridBackstopBlockedChecker.IsBlocked(feet, world);
  }

  private static Vector2? TryKeepAxis(
    Vector2 previousCenter,
    Vector2 candidateCenter,
    bool keepX,
    MapPhysicsCollisionWorld world)
  {
    var trial = keepX
      ? new Vector2(candidateCenter.X, previousCenter.Y)
      : new Vector2(previousCenter.X, candidateCenter.Y);
    if (IsBackstopBlocked(trial, world))
      return null;
    return trial;
  }
}
