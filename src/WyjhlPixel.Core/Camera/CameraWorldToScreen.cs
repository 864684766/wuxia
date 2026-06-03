using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 将世界坐标转换为屏幕坐标（平移 + 统一缩放，不依赖 SpriteBatch 变换矩阵）。
/// </summary>
public static class CameraWorldToScreen
{
  /// <summary>
  /// 世界点映射到屏幕点。
  /// </summary>
  /// <param name="world">世界坐标。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放（&lt;1 缩小 / 看得更多）。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <returns>屏幕坐标。</returns>
  public static Vector2 ToScreen(
    Vector2 world,
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    var frame = CameraFrameScreenStateBuilder.Build(
      cameraPosition, zoom, viewportWidth, viewportHeight);
    return ToScreen(world, frame);
  }

  /// <summary>
  /// 世界点映射到屏幕点（使用本帧统一屏幕原点）。
  /// </summary>
  /// <param name="world">世界坐标。</param>
  /// <param name="frame">本帧屏幕空间状态。</param>
  /// <returns>屏幕坐标。</returns>
  public static Vector2 ToScreen(Vector2 world, CameraFrameScreenState frame)
  {
    return CameraScreenSpaceWorldMapper.ToScreen(world, frame);
  }
}
