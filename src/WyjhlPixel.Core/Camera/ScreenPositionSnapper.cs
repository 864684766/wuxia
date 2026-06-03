using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 逻辑屏幕坐标取整，保证 PointClamp 采样稳定。
/// </summary>
public static class ScreenPositionSnapper
{
  /// <summary>
  /// 将屏幕坐标四舍五入到整像素。
  /// </summary>
  /// <param name="screen">原始屏幕坐标。</param>
  /// <returns>整像素屏幕坐标。</returns>
  public static Vector2 Snap(Vector2 screen)
  {
    return new Vector2(MathF.Round(screen.X), MathF.Round(screen.Y));
  }
}
