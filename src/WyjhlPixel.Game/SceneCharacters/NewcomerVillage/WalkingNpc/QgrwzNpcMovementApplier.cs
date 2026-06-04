using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 乞丐老人移动（地图碰撞 + 与主角/静态 NPC 圆形分离）。
/// </summary>
public static class QgrwzNpcMovementApplier
{
  /// <summary>
  /// 尝试移动并返回是否受阻。
  /// </summary>
  public static bool TryMove(
    QgrwzNpcState state,
    Vector2 delta,
    MapPhysicsCollisionWorld physics,
    Vector2 playerFeet)
  {
    var before = state.Position;
    var afterMap = CircleObstacleMovementSolver.TryMoveFeet(
      before,
      delta,
      physics,
      QgrwzNpcPhysicsConfig.CircleRadius,
      QgrwzNpcPhysicsConfig.CircleCenterOffsetY);
    afterMap = MapPhysicsWorldBoundsClamp.ClampFeet(afterMap, physics);
    if (CircleFeetOverlapTester.Overlaps(
        afterMap,
        QgrwzNpcPhysicsConfig.CircleRadius,
        QgrwzNpcPhysicsConfig.CircleCenterOffsetY,
        playerFeet,
        NewcomerVillagePlayerPhysicsConfig.CircleRadius,
        NewcomerVillagePlayerPhysicsConfig.CircleCenterOffsetY))
    {
      return true;
    }
    foreach (var other in NewcomerVillageSceneCharacterPlacements.All)
    {
      if (CircleFeetOverlapTester.Overlaps(
          afterMap,
          QgrwzNpcPhysicsConfig.CircleRadius,
          QgrwzNpcPhysicsConfig.CircleCenterOffsetY,
          other.WorldBottomCenter,
          NewcomerVillageSceneCharacterCollisionRadiusResolver.Resolve(other.CharacterId),
          QgrwzNpcPhysicsConfig.CircleCenterOffsetY))
      {
        return true;
      }
    }
    state.Position = afterMap;
    float expected = delta.Length();
    if (expected <= 0.0001f)
      return false;
    float moved = Vector2.Distance(before, afterMap);
    return moved < expected * QgrwzNpcPhysicsConfig.BlockedMoveRatioThreshold;
  }
}
