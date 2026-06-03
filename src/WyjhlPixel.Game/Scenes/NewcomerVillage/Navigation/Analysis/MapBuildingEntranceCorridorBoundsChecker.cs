using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 判定格子是否落在任一建筑入口走廊补丁内。
/// </summary>
public static class MapBuildingEntranceCorridorBoundsChecker
{
  /// <summary>
  /// 判定是否位于入口走廊可走范围。
  /// </summary>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <returns>是否在范围内。</returns>
  public static bool IsInCorridor(int tileX, int tileY)
  {
    foreach (var rect in MapBuildingEntranceCorridorPatchConfig.Corridors)
    {
      if (IsInsideRect(tileX, tileY, rect))
        return true;
    }
    return false;
  }

  private static bool IsInsideRect(
    int tileX,
    int tileY,
    BuildingEntranceCorridorPatchRect rect)
  {
    return tileX >= rect.MinTileX
      && tileX <= rect.MaxTileX
      && tileY >= rect.MinTileY
      && tileY <= rect.MaxTileY;
  }
}
