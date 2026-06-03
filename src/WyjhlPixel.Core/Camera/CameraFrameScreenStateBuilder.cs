using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 根据相机参数构建单帧屏幕空间状态。
/// </summary>
public static class CameraFrameScreenStateBuilder
{
  /// <summary>
  /// 构建本帧屏幕空间状态。
  /// </summary>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">相机缩放。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <returns>屏幕空间状态。</returns>
  public static CameraFrameScreenState Build(
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    float drawZoom = CameraDrawZoomResolver.Resolve(zoom);
    var snapped = CameraPositionSnapper.Snap(cameraPosition, zoom);
    var origin = ComputeOrigin(snapped, drawZoom, viewportWidth, viewportHeight);
    return new CameraFrameScreenState(origin, drawZoom, snapped);
  }

  private static Vector2 ComputeOrigin(
    Vector2 snappedCamera,
    float drawZoom,
    int viewportWidth,
    int viewportHeight)
  {
    float halfW = viewportWidth * 0.5f;
    float halfH = viewportHeight * 0.5f;
    float x = (0f - snappedCamera.X) * drawZoom + halfW;
    float y = (0f - snappedCamera.Y) * drawZoom + halfH;
    return new Vector2(MathF.Round(x), MathF.Round(y));
  }
}
