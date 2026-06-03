namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

/// <summary>
/// 世界坐标对应的区块索引与编号。
/// </summary>
/// <param name="SectorX">区块列（0 起）。</param>
/// <param name="SectorY">区块行（0 起）。</param>
/// <param name="SectorId">区块编号（1 起，用于 S047 格式）。</param>
public readonly record struct MapDebugSectorMetrics(int SectorX, int SectorY, int SectorId);
