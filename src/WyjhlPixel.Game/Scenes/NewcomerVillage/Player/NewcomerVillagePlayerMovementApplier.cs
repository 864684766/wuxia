using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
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
  /// <param name="walkingNpcFeet">行走 NPC 脚底（可选，用于圆形阻挡）。</param>
  public static void Apply(
    NewcomerVillagePlayerState state,
    MapPhysicsCollisionWorld physics,
    Vector2 delta,
    Vector2? walkingNpcFeet = null)
  {
    var before = state.Position;
    var next = CircleObstacleMovementSolver.TryMoveFeet(
      state.Position, delta, physics);
    next = MapPhysicsWorldBoundsClamp.ClampFeet(next, physics);
    if (walkingNpcFeet is not null
        && WouldOverlapWalkingNpc(next, walkingNpcFeet.Value))
    {
      state.Position = before;
      return;
    }
    state.Position = next;
  }

  private static bool WouldOverlapWalkingNpc(Vector2 playerFeet, Vector2 npcFeet)
  {
    return CircleFeetOverlapTester.Overlaps(
      playerFeet,
      NewcomerVillagePlayerPhysicsConfig.CircleRadius,
      NewcomerVillagePlayerPhysicsConfig.CircleCenterOffsetY,
      npcFeet,
      QgrwzNpcPhysicsConfig.CircleRadius,
      QgrwzNpcPhysicsConfig.CircleCenterOffsetY);
  }
}
