using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 圆形碰撞体矢量移动（分离轴滑墙 + MTV + 网格兜底）。
/// </summary>
public static class NewcomerVillagePlayerMovementApplier
{
  /// <summary>
  /// 尝试移动主角并更新位置。
  /// </summary>
  /// <param name="state">主角状态。</param>
  /// <param name="physics">物理世界。</param>
  /// <param name="delta">位移向量。</param>
  public static void Apply(
    NewcomerVillagePlayerState state,
    MapPhysicsCollisionWorld physics,
    Vector2 delta)
  {
    var next = CircleObstacleMovementSolver.TryMoveFeet(
      state.Position, delta, physics);
    state.Position = MapPhysicsWorldBoundsClamp.ClampFeet(next, physics);
  }
}
