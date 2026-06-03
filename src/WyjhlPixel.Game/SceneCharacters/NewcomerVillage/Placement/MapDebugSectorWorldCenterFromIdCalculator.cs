using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Placement;

/// <summary>
/// 由调试区块编号（如 S080）计算世界中心坐标。
/// </summary>
public static class MapDebugSectorWorldCenterFromIdCalculator
{
  /// <summary>
  /// 解析区块中心世界坐标。
  /// </summary>
  /// <param name="sectorId">区块编号（1 起）。</param>
  /// <returns>世界坐标（像素）。</returns>
  public static Vector2 ResolveCenter(int sectorId)
  {
    int index = sectorId - 1;
    int sectorX = index % MapDebugGridConfig.SectorCountX;
    int sectorY = index / MapDebugGridConfig.SectorCountX;
    return MapDebugSectorBoundsBuilder.BuildWorldCenter(sectorX, sectorY);
  }
}
