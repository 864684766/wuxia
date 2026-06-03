using WyjhlPixel.Game.Scenes.NewcomerVillage.Config.Layout;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 合并各分区建筑摆放为完整新手村布局。
/// </summary>
public static class NewcomerVillageBuildingPlacements
{
  /// <summary>按底图村道划分的全部建筑。</summary>
  public static readonly BuildingPlacementEntry[] Preview = MergeAll();

  /// <summary>
  /// 合并民居、广场、商铺、东南内街、西北河岸与南侧草地区。
  /// </summary>
  /// <returns>全部摆放条目。</returns>
  private static BuildingPlacementEntry[] MergeAll()
  {
    return NewcomerVillageBuildingPlacementSegmentMerger.Merge(
      NewcomerVillageResidentialPlacements.UpperRow,
      NewcomerVillagePlazaPlacements.MiddleRow,
      NewcomerVillageShopPlacements.Shops,
      NewcomerVillageLowerEastPlacements.LowerEast,
      NewcomerVillageWestBankPlacements.WestBank,
      NewcomerVillageLowerSouthPlacements.LowerSouth,
      NewcomerVillageDecorPlacements.Decor);
  }
}
