namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 各建筑入口与村道之间的强制可走走廊（8px 分析格，覆盖建筑阻挡）。
/// </summary>
public static class MapBuildingEntranceCorridorPatchConfig
{
  /// <summary>全部入口走廊矩形（由底图路径分析生成）。</summary>
  public static readonly BuildingEntranceCorridorPatchRect[] Corridors =
  {
    new(10, 13, 21, 22),
    new(46, 48, 23, 25),
    new(51, 53, 29, 31),
    new(
      NewcomerVillageBuildingSector027EntranceCorridorConfig.PathApproachMinTileX,
      NewcomerVillageBuildingSector027EntranceCorridorConfig.PathApproachMaxTileX,
      NewcomerVillageBuildingSector027EntranceCorridorConfig.PathApproachMinTileY,
      NewcomerVillageBuildingSector027EntranceCorridorConfig.PathApproachMaxTileY),
    new(
      NewcomerVillageBuildingSector027EntranceCorridorConfig.DoorMinTileX,
      NewcomerVillageBuildingSector027EntranceCorridorConfig.DoorMaxTileX,
      NewcomerVillageBuildingSector027EntranceCorridorConfig.DoorTileY,
      NewcomerVillageBuildingSector027EntranceCorridorConfig.DoorTileY),
    new(9, 11, 45, 47),
    new(49, 55, 42, 44),
    new(42, 46, 51, 53),
    new(8, 11, 58, 60),
    new(36, 38, 66, 68),
    new(52, 54, 66, 68),
    new(54, 56, 56, 58),
  };
}
