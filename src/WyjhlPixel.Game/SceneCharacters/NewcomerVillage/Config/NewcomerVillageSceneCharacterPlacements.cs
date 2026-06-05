using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Placement;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 新手村全部场景人物摆放列表。
/// </summary>
public static class NewcomerVillageSceneCharacterPlacements
{
  /// <summary>本场景已启用的人物（预览用）。</summary>
  public static readonly SceneCharacterPlacementEntry[] All =
  {
    new(
      NewcomerVillageSceneCharacterIds.Farmer,
      NewcomerVillageFarmerWorldPositionBuilder.Build()),
    new(
      NewcomerVillageSceneCharacterIds.WomanFarmer,
      NewcomerVillageWomanFarmerWorldPositionBuilder.Build()),
    new(
      NewcomerVillageSceneCharacterIds.FishermanS124,
      NewcomerVillageFishermanS124WorldPositionBuilder.Build()),
    new(
      NewcomerVillageSceneCharacterIds.TaoistS100,
      NewcomerVillageTaoistS100WorldPositionBuilder.Build()),
  };
}
