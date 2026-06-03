using WyjhlPixel.Core.PixelArt;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 解析世界到屏幕映射时使用的像素对齐缩放。
/// </summary>
public static class CameraDrawZoomResolver
{
  /// <summary>
  /// 将相机缩放吸附为绘制用缩放（与目标矩形尺寸一致）。
  /// </summary>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <returns>绘制缩放。</returns>
  public static float Resolve(float cameraZoom)
  {
    return PixelPerfectScaleSnapper.Snap(cameraZoom);
  }
}
