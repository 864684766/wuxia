namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 分析得到的阻挡/可走格子掩码。
/// </summary>
public sealed class MapAnalyzedBlockedMask
{
  /// <summary>列数。</summary>
  public int Columns { get; }

  /// <summary>行数。</summary>
  public int Rows { get; }

  /// <summary>格子边长（世界像素）。</summary>
  public int TileSize { get; }

  /// <summary>阻挡掩码。</summary>
  public bool[,] Blocked { get; }

  /// <summary>
  /// 创建掩码结果。
  /// </summary>
  /// <param name="columns">列数。</param>
  /// <param name="rows">行数。</param>
  /// <param name="tileSize">格子边长。</param>
  /// <param name="blocked">阻挡数组。</param>
  public MapAnalyzedBlockedMask(
    int columns,
    int rows,
    int tileSize,
    bool[,] blocked)
  {
    Columns = columns;
    Rows = rows;
    TileSize = tileSize;
    Blocked = blocked;
  }

  /// <summary>
  /// 查询格子是否阻挡。
  /// </summary>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <returns>是否阻挡。</returns>
  public bool IsBlocked(int tileX, int tileY)
  {
    if (tileX < 0 || tileY < 0 || tileX >= Columns || tileY >= Rows)
      return true;
    return Blocked[tileY, tileX];
  }
}
