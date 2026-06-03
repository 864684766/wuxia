namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 判断分析格索引是否在网格范围内。
/// </summary>
public static class MapWalkabilityTileBoundsChecker
{
  /// <summary>
  /// 格子是否在有效范围内。
  /// </summary>
  /// <param name="columns">列数。</param>
  /// <param name="rows">行数。</param>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <returns>是否在范围内。</returns>
  public static bool IsWithinGrid(
    int columns,
    int rows,
    int tileX,
    int tileY)
  {
    return tileX >= 0 && tileY >= 0 && tileX < columns && tileY < rows;
  }
}
