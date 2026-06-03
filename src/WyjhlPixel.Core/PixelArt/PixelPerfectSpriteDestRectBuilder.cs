using System;
using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Camera;

namespace WyjhlPixel.Core.PixelArt;

/// <summary>
/// 按世界底边中心构建与底图网格对齐的整数目标矩形。
/// </summary>
public static class PixelPerfectSpriteDestRectBuilder
{
  /// <summary>
  /// 由世界底边中心构建整数目标矩形（角点对齐，避免中心先取整偏移）。
  /// </summary>
  /// <param name="frame">本帧屏幕空间状态。</param>
  /// <param name="worldBottomCenter">世界底边中心。</param>
  /// <param name="sourceWidth">源宽。</param>
  /// <param name="sourceHeight">源高。</param>
  /// <param name="worldScale">精灵世界缩放。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <returns>整数像素矩形。</returns>
  public static Rectangle FromWorldBottomCenter(
    CameraFrameScreenState frame,
    Vector2 worldBottomCenter,
    int sourceWidth,
    int sourceHeight,
    float worldScale,
    float cameraZoom)
  {
    float drawScale = PixelPerfectScaleSnapper.Snap(cameraZoom * worldScale);
    int destW = PixelPerfectSizeScaler.Scale(sourceWidth, drawScale);
    int destH = PixelPerfectSizeScaler.Scale(sourceHeight, drawScale);
    var topLeft = ComputeWorldTopLeft(
      worldBottomCenter, sourceWidth, sourceHeight, worldScale);
    return BuildFromWorldTopLeft(frame, topLeft, destW, destH);
  }

  private static Vector2 ComputeWorldTopLeft(
    Vector2 worldBottomCenter,
    int sourceWidth,
    int sourceHeight,
    float worldScale)
  {
    float halfW = sourceWidth * worldScale * 0.5f;
    float topY = worldBottomCenter.Y - sourceHeight * worldScale;
    float leftX = worldBottomCenter.X - halfW;
    return new Vector2(leftX, topY);
  }

  private static Rectangle BuildFromWorldTopLeft(
    CameraFrameScreenState frame,
    Vector2 worldTopLeft,
    int destW,
    int destH)
  {
    var screen = CameraScreenSpaceWorldMapper.ToScreen(worldTopLeft, frame);
    int x = (int)MathF.Round(screen.X);
    int y = (int)MathF.Round(screen.Y);
    return new Rectangle(x, y, destW, destH);
  }
}
