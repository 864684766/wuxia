using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 构建世界层 SpriteBatch 统一变换矩阵（底图与精灵共用）。
/// </summary>
public static class CameraWorldRenderMatrixBuilder
{
  /// <summary>
  /// 构建世界绘制矩阵。
  /// </summary>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">相机缩放。</param>
  /// <param name="viewportWidth">逻辑视口宽。</param>
  /// <param name="viewportHeight">逻辑视口高。</param>
  /// <returns>变换矩阵。</returns>
  public static Matrix Build(
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    float drawZoom = CameraDrawZoomResolver.Resolve(zoom);
    var snapped = CameraPositionSnapper.Snap(cameraPosition, zoom);
    return CameraTransformMatrix.Create(
      snapped, drawZoom, viewportWidth, viewportHeight);
  }
}
