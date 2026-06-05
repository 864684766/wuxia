using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 汇总建筑与场景 NPC 对主角深度排序 Y 的最终修正。
/// </summary>
public static class PlayerWorldDepthSortYResolver
{
  /// <summary>
  /// 解析主角用于深度排序的世界 Y。
  /// </summary>
  /// <param name="playerFeet">主角脚底坐标。</param>
  /// <param name="placements">全部建筑摆放。</param>
  /// <param name="sceneCharacters">场景人物摆放。</param>
  /// <returns>修正后的排序 Y。</returns>
  public static float Resolve(
    Vector2 playerFeet,
    BuildingPlacementEntry[] placements,
    SceneCharacterPlacementEntry[] sceneCharacters)
  {
    float sortY = playerFeet.Y;
    for (int i = 0; i < placements.Length; i++)
      sortY = ApplyOneBuilding(sortY, playerFeet, placements[i]);
    for (int i = 0; i < sceneCharacters.Length; i++)
      sortY = ApplyOneSceneCharacter(sortY, playerFeet, sceneCharacters[i]);
    return sortY;
  }

  private static float ApplyOneSceneCharacter(
    float currentSortY,
    Vector2 playerFeet,
    SceneCharacterPlacementEntry placement)
  {
    return PlayerSceneCharacterFrontSortYResolver.ResolveForCharacter(
      playerFeet, placement, currentSortY);
  }

  private static float ApplyOneBuilding(
    float currentSortY,
    Vector2 playerFeet,
    BuildingPlacementEntry placement)
  {
    float raised = PlayerBuildingFrontSortYResolver.ResolveForBuilding(playerFeet, placement);
    return raised > currentSortY ? raised : currentSortY;
  }
}
