namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

/// <summary>
/// 格式化区块编号字符串。
/// </summary>
public static class MapDebugSectorLabelFormatter
{
  /// <summary>
  /// 格式化为 S047 样式（三位数字）。
  /// </summary>
  /// <param name="sectorId">区块编号（1 起）。</param>
  /// <returns>标签字符串。</returns>
  public static string Format(int sectorId)
  {
    return $"S{sectorId:D3}";
  }
}
