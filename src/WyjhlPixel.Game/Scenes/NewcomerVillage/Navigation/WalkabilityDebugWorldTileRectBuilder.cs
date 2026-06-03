using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 构建行走调试格子的世界坐标矩形。
/// </summary>
public static class WalkabilityDebugWorldTileRectBuilder
{
  /// <summary>
  /// 构建世界格子矩形。
  /// </summary>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <param name="tileSize">格子边长。</param>
  /// <returns>世界矩形。</returns>
  public static Rectangle Build(int tileX, int tileY, int tileSize)
  {
    int x = tileX * tileSize;
    int y = tileY * tileSize;
    return new Rectangle(x, y, tileSize, tileSize);
  }
}
