namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 行走分析网格尺寸（列、行、格子边长）。
/// </summary>
public sealed class MapWalkabilityGrid
{
  /// <summary>列数。</summary>
  public int Columns { get; }

  /// <summary>行数。</summary>
  public int Rows { get; }

  /// <summary>格子边长（世界像素）。</summary>
  public int TileSize { get; }

  /// <summary>
  /// 创建分析网格尺寸。
  /// </summary>
  /// <param name="columns">列数。</param>
  /// <param name="rows">行数。</param>
  /// <param name="tileSize">格子边长。</param>
  public MapWalkabilityGrid(int columns, int rows, int tileSize)
  {
    Columns = columns;
    Rows = rows;
    TileSize = tileSize;
  }
}
