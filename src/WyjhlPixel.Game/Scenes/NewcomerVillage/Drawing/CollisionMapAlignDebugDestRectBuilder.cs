using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Core.PixelArt;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 计算对照模式下纹理在屏幕上的目标矩形。
/// </summary>
public static class CollisionMapAlignDebugDestRectBuilder
{
  /// <summary>
  /// 构建与底图同屏幕尺寸的矩形（世界左上角锚点）。
  /// </summary>
  /// <param name="textureWidth">纹理宽。</param>
  /// <param name="textureHeight">纹理高。</param>
  /// <param name="worldTopLeft">世界左上角。</param>
  /// <param name="frame">本帧屏幕空间状态。</param>
  /// <param name="zoom">缩放。</param>
  /// <returns>屏幕矩形。</returns>
  public static Rectangle Build(
    int textureWidth,
    int textureHeight,
    Vector2 worldTopLeft,
    CameraFrameScreenState frame,
    float zoom)
  {
    return PixelPerfectWorldTopLeftDestRectBuilder.Build(
      frame, worldTopLeft, textureWidth, textureHeight, zoom);
  }
}
