namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 建筑入口至村道的强制可走走廊矩形（含端点，格索引）。
/// </summary>
/// <param name="MinTileX">最小列（含）。</param>
/// <param name="MaxTileX">最大列（含）。</param>
/// <param name="MinTileY">最小行（含）。</param>
/// <param name="MaxTileY">最大行（含）。</param>
public readonly record struct BuildingEntranceCorridorPatchRect(
  int MinTileX,
  int MaxTileX,
  int MinTileY,
  int MaxTileY);
