using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config.Layout;

/// <summary>
/// 功能铺面：沿村道分叉与台地分散（非一字排开）。
/// </summary>
public static class NewcomerVillageShopPlacements
{
  /// <summary>
  /// 医馆(S042)、裁缝(下层西)、铁匠(S066)、
  /// 钱庄(东内街)、客栈(S091)。
  /// </summary>
  public static readonly BuildingPlacementEntry[] Shops =
  {
    new(
      NewcomerVillageBuildingSector042MedicalPlacementConfig.MedicalHallSpriteId,
      new Vector2(
        NewcomerVillageBuildingSector042MedicalPlacementConfig.MedicalHallBottomCenterX,
        NewcomerVillageBuildingSector042MedicalPlacementConfig.MedicalHallBottomCenterY)),
    new(10, new Vector2(225f, 710f)),
    new(
      NewcomerVillageBuildingSector066BlacksmithPlacementConfig.BlacksmithSpriteId,
      new Vector2(
        NewcomerVillageBuildingSector066BlacksmithPlacementConfig.BlacksmithBottomCenterX,
        NewcomerVillageBuildingSector066BlacksmithPlacementConfig.BlacksmithBottomCenterY)),
    new(
      NewcomerVillageBuildingSector068MoneyShopPlacementConfig.MoneyShopSpriteId,
      new Vector2(
        NewcomerVillageBuildingSector068MoneyShopPlacementConfig.MoneyShopBottomCenterX,
        NewcomerVillageBuildingSector068MoneyShopPlacementConfig.MoneyShopBottomCenterY)),
    new(
      NewcomerVillageBuildingSector091InnPlacementConfig.InnSpriteId,
      new Vector2(
        NewcomerVillageBuildingSector091InnPlacementConfig.InnBottomCenterX,
        NewcomerVillageBuildingSector091InnPlacementConfig.InnBottomCenterY)),
  };
}
