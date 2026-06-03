using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config.Layout;

/// <summary>
/// 南侧草地（S114/S115 住宅与 S116/S117 杂货）。
/// </summary>
public static class NewcomerVillageLowerSouthPlacements
{
  /// <summary>S114 住宅与 S117 杂货。</summary>
  public static readonly BuildingPlacementEntry[] LowerSouth =
  {
    new(
      NewcomerVillageBuildingSector114PlacementConfig.RelocatedHouseSpriteId,
      new Vector2(
        NewcomerVillageBuildingSector114PlacementConfig.RelocatedHouseBottomCenterX,
        NewcomerVillageBuildingSector114PlacementConfig.RelocatedHouseBottomCenterY)),
    new(
      NewcomerVillageBuildingSector117GroceryPlacementConfig.GrocerySpriteId,
      new Vector2(
        NewcomerVillageBuildingSector117GroceryPlacementConfig.GroceryBottomCenterX,
        NewcomerVillageBuildingSector117GroceryPlacementConfig.GroceryBottomCenterY)),
  };
}
