namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 调试用地形分色网格。
/// </summary>
public sealed class MapAnalyzedDebugTerrainGrid
{
  /// <summary>列数。</summary>
  public int Columns { get; }

  /// <summary>行数。</summary>
  public int Rows { get; }

  /// <summary>格子边长（世界像素）。</summary>
  public int TileSize { get; }

  private readonly WalkabilityDebugTerrainKind[,] _kinds;

  /// <summary>
  /// 创建地形网格。
  /// </summary>
  /// <param name="columns">列数。</param>
  /// <param name="rows">行数。</param>
  /// <param name="tileSize">格子边长。</param>
  /// <param name="kinds">地形数组。</param>
  public MapAnalyzedDebugTerrainGrid(
    int columns,
    int rows,
    int tileSize,
    WalkabilityDebugTerrainKind[,] kinds)
  {
    Columns = columns;
    Rows = rows;
    TileSize = tileSize;
    _kinds = kinds;
  }

  /// <summary>
  /// 读取格子调试地形。
  /// </summary>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <returns>地形类别。</returns>
  public WalkabilityDebugTerrainKind GetKind(int tileX, int tileY)
  {
    if (tileX < 0 || tileY < 0 || tileX >= Columns || tileY >= Rows)
      return WalkabilityDebugTerrainKind.None;
    return _kinds[tileY, tileX];
  }
}
