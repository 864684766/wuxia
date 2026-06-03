using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config.Layout;

/// <summary>
/// 东南内街（S104/S105 交界）鬼屋摆放。
/// </summary>
public static class NewcomerVillageLowerEastPlacements
{
  /// <summary>S105 鬼屋（原 S093 塔楼位改鬼屋造型）。</summary>
  public static readonly BuildingPlacementEntry[] LowerEast =
  {
    new(
      NewcomerVillageBuildingSector105HauntedHousePlacementConfig.HauntedHouseSpriteId,
      new Vector2(
        NewcomerVillageBuildingSector105HauntedHousePlacementConfig.HauntedHouseBottomCenterX,
        NewcomerVillageBuildingSector105HauntedHousePlacementConfig.HauntedHouseBottomCenterY)),
  };
}
