namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 视口内可见格子索引范围。
/// </summary>
public readonly struct WalkabilityDebugVisibleTileRange
{
  /// <summary>起始列（含）。</summary>
  public int StartColumn { get; }

  /// <summary>结束列（不含）。</summary>
  public int EndColumn { get; }

  /// <summary>起始行（含）。</summary>
  public int StartRow { get; }

  /// <summary>结束行（不含）。</summary>
  public int EndRow { get; }

  /// <summary>
  /// 创建可见范围。
  /// </summary>
  /// <param name="startColumn">起始列。</param>
  /// <param name="endColumn">结束列。</param>
  /// <param name="startRow">起始行。</param>
  /// <param name="endRow">结束行。</param>
  public WalkabilityDebugVisibleTileRange(
    int startColumn,
    int endColumn,
    int startRow,
    int endRow)
  {
    StartColumn = startColumn;
    EndColumn = endColumn;
    StartRow = startRow;
    EndRow = endRow;
  }
}
