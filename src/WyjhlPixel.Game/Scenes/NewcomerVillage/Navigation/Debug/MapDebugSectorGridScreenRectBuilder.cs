using System;
using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Core.PixelArt;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

/// <summary>
/// 将区块世界矩形转为屏幕矩形（与底图角点对齐）。
/// </summary>
public static class MapDebugSectorGridScreenRectBuilder
{
  /// <summary>
  /// 构建屏幕矩形。
  /// </summary>
  /// <param name="worldRect">世界矩形。</param>
  /// <param name="frame">本帧屏幕空间状态。</param>
  /// <returns>屏幕矩形。</returns>
  public static Rectangle Build(Rectangle worldRect, CameraFrameScreenState frame)
  {
    var topLeft = CameraScreenSpaceWorldMapper.ToScreen(
      new Vector2(worldRect.X, worldRect.Y), frame);
    int w = PixelPerfectSizeScaler.Scale(worldRect.Width, frame.DrawZoom);
    int h = PixelPerfectSizeScaler.Scale(worldRect.Height, frame.DrawZoom);
    int x = (int)MathF.Round(topLeft.X);
    int y = (int)MathF.Round(topLeft.Y);
    return new Rectangle(x, y, w, h);
  }
}
