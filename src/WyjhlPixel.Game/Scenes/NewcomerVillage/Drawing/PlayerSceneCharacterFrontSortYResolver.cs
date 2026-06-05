using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 当主角站在场景 NPC 正前方时抬升排序 Y，避免 NPC 叠在主角上。
/// </summary>
public static class PlayerSceneCharacterFrontSortYResolver
{
  /// <summary>
  /// 计算单个场景 NPC 对主角排序 Y 的抬升值。
  /// </summary>
  /// <param name="playerFeet">主角脚底坐标。</param>
  /// <param name="placement">场景人物摆放。</param>
  /// <param name="currentSortY">当前排序 Y。</param>
  /// <returns>抬升后的排序 Y。</returns>
  public static float ResolveForCharacter(
    Vector2 playerFeet,
    SceneCharacterPlacementEntry placement,
    float currentSortY)
  {
    float radius = NewcomerVillageSceneCharacterCollisionRadiusResolver.Resolve(
      placement.CharacterId);
    if (!PlayerSceneCharacterHorizontalOverlapChecker.Overlaps(
        playerFeet, placement.WorldBottomCenter, radius))
      return currentSortY;
    if (!IsNearOrSouthOfFootLine(playerFeet.Y, placement.WorldBottomCenter.Y))
      return currentSortY;
    float raised = placement.WorldBottomCenter.Y
      + MapWorldDepthSortConfig.PlayerInFrontOfSceneCharacterSortEpsilon;
    return raised > currentSortY ? raised : currentSortY;
  }

  private static bool IsNearOrSouthOfFootLine(float playerY, float npcFootY)
  {
    return playerY >= npcFootY - MapWorldDepthSortConfig.SceneCharacterFootLineTolerancePixels;
  }
}
