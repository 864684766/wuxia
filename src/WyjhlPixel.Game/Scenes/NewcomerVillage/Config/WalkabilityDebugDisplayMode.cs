namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 行走区域调试 overlay 的显示方式。
/// </summary>
public enum WalkabilityDebugDisplayMode
{
  /// <summary>按地形分色：水/林/石墙（默认可区分边界）。</summary>
  TerrainTint = 0,

  /// <summary>半透明色块：红不可走 / 淡绿可走。</summary>
  TileTint = 1,

  /// <summary>交界线段：红/绿表示边界两侧（较难读）。</summary>
  BoundaryLines = 2,
}
