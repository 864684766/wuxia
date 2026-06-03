namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 世界像素强制可走矩形。
/// </summary>
/// <param name="MinX">最小 X。</param>
/// <param name="MaxX">最大 X。</param>
/// <param name="MinY">最小 Y。</param>
/// <param name="MaxY">最大 Y。</param>
public readonly record struct MapForcedWalkablePatchRect(
  float MinX,
  float MaxX,
  float MinY,
  float MaxY);
