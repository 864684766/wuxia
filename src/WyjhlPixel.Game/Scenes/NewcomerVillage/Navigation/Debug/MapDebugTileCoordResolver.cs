using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

/// <summary>
/// 由世界坐标计算分析格子索引。
/// </summary>
public static class MapDebugTileCoordResolver
{
  /// <summary>
  /// 解析世界点为格子坐标。
  /// </summary>
  /// <param name="world">世界坐标。</param>
  /// <returns>格子 (X,Y)。</returns>
  public static Point FromWorld(Vector2 world)
  {
    int tileSize = MapAnalysisConfig.TileSize;
    int tx = (int)(world.X / tileSize);
    int ty = (int)(world.Y / tileSize);
    return new Point(tx, ty);
  }
}
