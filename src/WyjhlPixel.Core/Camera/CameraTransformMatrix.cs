using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 根据相机参数构建 SpriteBatch 变换矩阵。
/// </summary>
public static class CameraTransformMatrix
{
  /// <summary>
  /// 构建以相机 Position 为中心、按 Zoom 缩放的世界变换。
  /// </summary>
  /// <param name="position">相机焦点世界坐标。</param>
  /// <param name="zoom">缩放倍数。</param>
  /// <param name="viewportWidth">逻辑视口宽。</param>
  /// <param name="viewportHeight">逻辑视口高。</param>
  /// <returns>变换矩阵。</returns>
  public static Matrix Create(
    Vector2 position,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    float halfW = viewportWidth * 0.5f;
    float halfH = viewportHeight * 0.5f;
    return Matrix.CreateTranslation(halfW, halfH, 0f)
      * Matrix.CreateScale(zoom, zoom, 1f)
      * Matrix.CreateTranslation(-position.X, -position.Y, 0f);
  }
}
