using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

/// <summary>
/// 计算区块世界像素尺寸。
/// </summary>
public static class MapDebugSectorWorldSizeCalculator
{
  /// <summary>
  /// 计算单区块宽度（世界像素）。
  /// </summary>
  /// <returns>区块宽度。</returns>
  public static float GetSectorWidth()
  {
    return NewcomerVillageMapConfig.MapWidth / (float)MapDebugGridConfig.SectorCountX;
  }

  /// <summary>
  /// 计算单区块高度（世界像素）。
  /// </summary>
  /// <returns>区块高度。</returns>
  public static float GetSectorHeight()
  {
    return NewcomerVillageMapConfig.MapHeight / (float)MapDebugGridConfig.SectorCountY;
  }
}
