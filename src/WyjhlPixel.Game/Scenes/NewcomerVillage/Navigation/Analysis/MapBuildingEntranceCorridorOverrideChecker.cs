namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 判定建筑入口走廊是否应在最终阻挡掩码中强制可走。
/// </summary>
public static class MapBuildingEntranceCorridorOverrideChecker
{
  /// <summary>
  /// 判定是否强制可走（保证入口与村道连通）。
  /// </summary>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <returns>是否强制可走。</returns>
  public static bool IsForcedWalkable(int tileX, int tileY)
  {
    return MapBuildingEntranceCorridorBoundsChecker.IsInCorridor(tileX, tileY);
  }
}
