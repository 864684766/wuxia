using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config.Layout;

/// <summary>
/// 北侧民居：左上聚落 + 沿村道北侧分散（参考示例图聚落式布局）。
/// </summary>
public static class NewcomerVillageResidentialPlacements
{
  /// <summary>大宅与神社（S029/S031 的 #1/#2、S040 误摆 #4 已移除）。</summary>
  public static readonly BuildingPlacementEntry[] UpperRow =
  {
    new(
      NewcomerVillageBuildingSector027PlacementConfig.LargeHouseSpriteId,
      new Vector2(
        NewcomerVillageBuildingSector027PlacementConfig.LargeHouseBottomCenterX,
        NewcomerVillageBuildingSector027PlacementConfig.LargeHouseBottomCenterY)),
    new(
      NewcomerVillageBuildingSector044TemplePlacementConfig.TempleSpriteId,
      new Vector2(
        NewcomerVillageBuildingSector044TemplePlacementConfig.TempleBottomCenterX,
        NewcomerVillageBuildingSector044TemplePlacementConfig.TempleBottomCenterY)),
  };
}
