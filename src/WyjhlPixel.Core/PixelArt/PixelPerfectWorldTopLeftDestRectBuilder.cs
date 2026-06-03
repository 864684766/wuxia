using System;
using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Camera;

namespace WyjhlPixel.Core.PixelArt;

/// <summary>
/// 按世界左上角构建与底图对齐的整数目标矩形。
/// </summary>
public static class PixelPerfectWorldTopLeftDestRectBuilder
{
  /// <summary>
  /// 构建目标矩形。
  /// </summary>
  /// <param name="frame">本帧屏幕空间状态。</param>
  /// <param name="worldTopLeft">世界左上角。</param>
  /// <param name="textureWidth">纹理宽。</param>
  /// <param name="textureHeight">纹理高。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <returns>整数像素矩形。</returns>
  public static Rectangle Build(
    CameraFrameScreenState frame,
    Vector2 worldTopLeft,
    int textureWidth,
    int textureHeight,
    float cameraZoom)
  {
    float mapScale = PixelPerfectScaleSnapper.Snap(cameraZoom);
    int destW = PixelPerfectSizeScaler.Scale(textureWidth, mapScale);
    int destH = PixelPerfectSizeScaler.Scale(textureHeight, mapScale);
    var screen = CameraScreenSpaceWorldMapper.ToScreen(worldTopLeft, frame);
    int x = (int)MathF.Round(screen.X);
    int y = (int)MathF.Round(screen.Y);
    return new Rectangle(x, y, destW, destH);
  }
}
