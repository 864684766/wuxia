using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 根据相机视口计算需绘制的格子范围。
/// </summary>
public static class WalkabilityDebugVisibleTileRangeFinder
{
  /// <summary>
  /// 计算可见格子范围（含 1 格边距）。
  /// </summary>
  /// <param name="columns">总列数。</param>
  /// <param name="rows">总行数。</param>
  /// <param name="tileSize">格子边长。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <returns>可见范围。</returns>
  public static WalkabilityDebugVisibleTileRange Find(
    int columns,
    int rows,
    int tileSize,
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    float halfW = viewportWidth * 0.5f / zoom;
    float halfH = viewportHeight * 0.5f / zoom;
    int minX = (int)((cameraPosition.X - halfW) / tileSize) - 1;
    int maxX = (int)((cameraPosition.X + halfW) / tileSize) + 2;
    int minY = (int)((cameraPosition.Y - halfH) / tileSize) - 1;
    int maxY = (int)((cameraPosition.Y + halfH) / tileSize) + 2;
    return new WalkabilityDebugVisibleTileRange(
      Clamp(minX, 0, columns),
      Clamp(maxX, 0, columns),
      Clamp(minY, 0, rows),
      Clamp(maxY, 0, rows));
  }

  private static int Clamp(int value, int min, int max)
  {
    if (value < min)
      return min;
    if (value > max)
      return max;
    return value;
  }
}
