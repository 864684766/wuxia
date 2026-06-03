using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Presentation;

/// <summary>
/// 将窗口坐标映射到逻辑像素坐标。
/// </summary>
public static class PixelGamePresentationWindowToLogicalMapper
{
  /// <summary>
  /// 映射窗口坐标；黑边或视口外返回 null。
  /// </summary>
  /// <param name="windowX">窗口 X。</param>
  /// <param name="windowY">窗口 Y。</param>
  /// <param name="viewport">呈现视口。</param>
  /// <param name="internalWidth">逻辑宽。</param>
  /// <param name="internalHeight">逻辑高。</param>
  /// <returns>逻辑坐标或 null。</returns>
  public static Vector2? Map(
    int windowX,
    int windowY,
    Rectangle viewport,
    int internalWidth,
    int internalHeight)
  {
    if (!viewport.Contains(windowX, windowY))
      return null;
    float scaleX = viewport.Width / (float)internalWidth;
    float scaleY = viewport.Height / (float)internalHeight;
    float x = (windowX - viewport.X) / scaleX;
    float y = (windowY - viewport.Y) / scaleY;
    return new Vector2(x, y);
  }
}
