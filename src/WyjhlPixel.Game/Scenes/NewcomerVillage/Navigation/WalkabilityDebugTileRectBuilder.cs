using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 将世界格子矩形转为屏幕像素矩形（对照模式等无相机矩阵时使用）。
/// </summary>
public static class WalkabilityDebugTileRectBuilder
{
  /// <summary>
  /// 构建格子屏幕矩形。
  /// </summary>
  /// <param name="tileX">列索引。</param>
  /// <param name="tileY">行索引。</param>
  /// <param name="tileSize">格子边长。</param>
  /// <param name="frame">本帧屏幕空间状态。</param>
  /// <param name="zoom">相机缩放（保留兼容）。</param>
  /// <returns>屏幕矩形。</returns>
  public static Rectangle Build(
    int tileX,
    int tileY,
    int tileSize,
    WyjhlPixel.Core.Camera.CameraFrameScreenState frame,
    float zoom)
  {
    _ = zoom;
    var world = WalkabilityDebugWorldTileRectBuilder.Build(tileX, tileY, tileSize);
    var screen = WyjhlPixel.Core.Camera.CameraScreenSpaceWorldMapper.ToScreen(
      new Vector2(world.X, world.Y), frame);
    int size = WyjhlPixel.Core.PixelArt.PixelPerfectSizeScaler.Scale(
      tileSize, frame.DrawZoom);
    int x = (int)System.MathF.Round(screen.X);
    int y = (int)System.MathF.Round(screen.Y);
    return new Rectangle(x, y, size, size);
  }
}
