using System;
using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 将相机焦点限制在地图边界内，避免露出地图外区域。
/// </summary>
public static class CameraBoundsClamp
{
  /// <summary>
  /// 夹紧相机焦点。
  /// </summary>
  /// <param name="position">当前焦点。</param>
  /// <param name="zoom">缩放倍数。</param>
  /// <param name="viewportWidth">逻辑视口宽。</param>
  /// <param name="viewportHeight">逻辑视口高。</param>
  /// <param name="mapWidth">地图宽。</param>
  /// <param name="mapHeight">地图高。</param>
  /// <returns>夹紧后的焦点。</returns>
  public static Vector2 Clamp(
    Vector2 position,
    float zoom,
    int viewportWidth,
    int viewportHeight,
    int mapWidth,
    int mapHeight)
  {
    float drawZoom = CameraDrawZoomResolver.Resolve(zoom);
    float halfViewW = viewportWidth / (2f * drawZoom);
    float halfViewH = viewportHeight / (2f * drawZoom);
    float minX = halfViewW;
    float maxX = Math.Max(minX, mapWidth - halfViewW);
    float minY = halfViewH;
    float maxY = Math.Max(minY, mapHeight - halfViewH);
    float x = Math.Clamp(position.X, minX, maxX);
    float y = Math.Clamp(position.Y, minY, maxY);
    return new Vector2(x, y);
  }
}
