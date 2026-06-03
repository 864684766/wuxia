using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 对相机焦点执行边界夹紧与像素网格吸附（吸附后再次夹紧）。
/// </summary>
public static class CameraSnapAndBoundsApplier
{
  /// <summary>
  /// 夹紧 → 吸附 → 再夹紧，避免露出地图外黑区。
  /// </summary>
  /// <param name="position">当前焦点。</param>
  /// <param name="zoom">相机缩放。</param>
  /// <param name="viewportWidth">逻辑视口宽。</param>
  /// <param name="viewportHeight">逻辑视口高。</param>
  /// <param name="mapWidth">地图宽。</param>
  /// <param name="mapHeight">地图高。</param>
  /// <returns>处理后的焦点。</returns>
  public static Vector2 Apply(
    Vector2 position,
    float zoom,
    int viewportWidth,
    int viewportHeight,
    int mapWidth,
    int mapHeight)
  {
    position = CameraBoundsClamp.Clamp(
      position, zoom, viewportWidth, viewportHeight, mapWidth, mapHeight);
    position = CameraPositionSnapper.Snap(position, zoom);
    return CameraBoundsClamp.Clamp(
      position, zoom, viewportWidth, viewportHeight, mapWidth, mapHeight);
  }
}
