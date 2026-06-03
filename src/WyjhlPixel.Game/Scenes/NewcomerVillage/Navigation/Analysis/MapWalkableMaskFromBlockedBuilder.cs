namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 由最终阻挡掩码反推可行走掩码（供边界线段提取）。
/// </summary>
public static class MapWalkableMaskFromBlockedBuilder
{
  /// <summary>
  /// 构建可行走掩码。
  /// </summary>
  /// <param name="blocked">阻挡掩码。</param>
  /// <param name="rows">行数。</param>
  /// <param name="cols">列数。</param>
  /// <returns>可行走掩码。</returns>
  public static bool[,] Build(bool[,] blocked, int rows, int cols)
  {
    var walkable = new bool[rows, cols];
    for (int ty = 0; ty < rows; ty++)
    {
      for (int tx = 0; tx < cols; tx++)
        walkable[ty, tx] = !blocked[ty, tx];
    }
    return walkable;
  }
}
