using System;
using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Camera;

namespace WyjhlPixel.Core.PixelArt;

/// <summary>
/// 构建与屏幕原点对齐的底图整数目标矩形。
/// </summary>
public static class PixelPerfectBaseMapDestRectBuilder
{
  /// <summary>
  /// 构建底图目标矩形。
  /// </summary>
  /// <param name="frame">本帧屏幕空间状态。</param>
  /// <param name="mapWidth">底图宽。</param>
  /// <param name="mapHeight">底图高。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <returns>整数像素矩形。</returns>
  public static Rectangle Build(
    CameraFrameScreenState frame,
    int mapWidth,
    int mapHeight,
    float cameraZoom)
  {
    return PixelPerfectWorldTopLeftDestRectBuilder.Build(
      frame, Vector2.Zero, mapWidth, mapHeight, cameraZoom);
  }
}
