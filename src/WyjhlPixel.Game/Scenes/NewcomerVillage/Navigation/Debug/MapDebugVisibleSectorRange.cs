namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

/// <summary>
/// 可见区块索引范围（含端点）。
/// </summary>
/// <param name="MinSectorX">最小列。</param>
/// <param name="MaxSectorX">最大列。</param>
/// <param name="MinSectorY">最小行。</param>
/// <param name="MaxSectorY">最大行。</param>
public readonly record struct MapDebugVisibleSectorRange(
  int MinSectorX,
  int MaxSectorX,
  int MinSectorY,
  int MaxSectorY);
