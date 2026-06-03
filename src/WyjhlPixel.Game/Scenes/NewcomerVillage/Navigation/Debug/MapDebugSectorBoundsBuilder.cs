using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

/// <summary>
/// 构建区块世界边界矩形。
/// </summary>
public static class MapDebugSectorBoundsBuilder
{
  /// <summary>
  /// 构建区块世界 AABB。
  /// </summary>
  /// <param name="sectorX">区块列。</param>
  /// <param name="sectorY">区块行。</param>
  /// <returns>世界矩形。</returns>
  public static Rectangle BuildWorldRect(int sectorX, int sectorY)
  {
    float w = MapDebugSectorWorldSizeCalculator.GetSectorWidth();
    float h = MapDebugSectorWorldSizeCalculator.GetSectorHeight();
    int x = (int)(sectorX * w);
    int y = (int)(sectorY * h);
    int rw = (int)System.Math.Ceiling(w);
    int rh = (int)System.Math.Ceiling(h);
    return new Rectangle(x, y, rw, rh);
  }

  /// <summary>
  /// 计算区块中心世界坐标。
  /// </summary>
  /// <param name="sectorX">区块列。</param>
  /// <param name="sectorY">区块行。</param>
  /// <returns>中心点。</returns>
  public static Vector2 BuildWorldCenter(int sectorX, int sectorY)
  {
    var rect = BuildWorldRect(sectorX, sectorY);
    return new Vector2(rect.X + rect.Width * 0.5f, rect.Y + rect.Height * 0.5f);
  }
}
