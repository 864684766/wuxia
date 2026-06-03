using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 将世界坐标映射到屏幕坐标（与底图角点对齐，不做逐点二次取整）。
/// </summary>
public static class CameraScreenSpaceWorldMapper
{
  /// <summary>
  /// 世界点映射到屏幕点（浮点，供矩形构建器再取整）。
  /// </summary>
  /// <param name="world">世界坐标。</param>
  /// <param name="frame">本帧屏幕空间状态。</param>
  /// <returns>屏幕坐标。</returns>
  public static Vector2 ToScreen(Vector2 world, CameraFrameScreenState frame)
  {
    float x = frame.Origin.X + world.X * frame.DrawZoom;
    float y = frame.Origin.Y + world.Y * frame.DrawZoom;
    return new Vector2(x, y);
  }
}
