using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config.Layout;

/// <summary>
/// 西北河岸（S097/S098 交界）建筑摆放。
/// </summary>
public static class NewcomerVillageWestBankPlacements
{
  /// <summary>S097/S098 交界侧翼民居（原 S051 迁入）。</summary>
  public static readonly BuildingPlacementEntry[] WestBank =
  {
    new(
      NewcomerVillageBuildingSector097098PlacementConfig.RelocatedSmallHouseSpriteId,
      new Vector2(
        NewcomerVillageBuildingSector097098PlacementConfig.RelocatedSmallHouseBottomCenterX,
        NewcomerVillageBuildingSector097098PlacementConfig.RelocatedSmallHouseBottomCenterY)),
  };
}
