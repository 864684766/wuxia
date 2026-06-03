namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 行走分析网格与边界线段过滤参数。
/// </summary>
public static class MapAnalysisConfig
{
  /// <summary>分析网格边长（像素），越小越贴边。</summary>
  public const int TileSize = 8;

  /// <summary>合并后丢弃的最短线段长度（世界像素，4px 网格宜偏小）。</summary>
  public const int MinSegmentLength = 4;
}
