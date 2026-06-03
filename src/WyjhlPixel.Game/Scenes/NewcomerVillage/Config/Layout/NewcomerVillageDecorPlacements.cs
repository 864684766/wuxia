using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config.Layout;

/// <summary>
/// 新手村装饰物摆放（水池等非建筑精灵）。
/// </summary>
public static class NewcomerVillageDecorPlacements
{
  /// <summary>装饰水池 #15（S029–S042 四块交界）。</summary>
  public static readonly BuildingPlacementEntry[] Decor =
  {
    new(
      NewcomerVillageBuildingSector029030PondPlacementConfig.PondSpriteId,
      NewcomerVillageBuildingSector029030PondPlacementConfig.ReadBottomCenter()),
  };
}
