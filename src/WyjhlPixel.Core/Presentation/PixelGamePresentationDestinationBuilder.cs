using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Core.Presentation;

/// <summary>
/// 计算离屏场景呈现到窗口的目标矩形。
/// </summary>
public static class PixelGamePresentationDestinationBuilder
{
  /// <summary>
  /// 构建呈现区域。
  /// </summary>
  /// <param name="backBufferWidth">后备缓冲宽。</param>
  /// <param name="backBufferHeight">后备缓冲高。</param>
  /// <param name="internalWidth">逻辑宽。</param>
  /// <param name="internalHeight">逻辑高。</param>
  /// <param name="fillWindow">是否拉伸铺满窗口。</param>
  /// <returns>目标矩形。</returns>
  public static Rectangle Build(
    int backBufferWidth,
    int backBufferHeight,
    int internalWidth,
    int internalHeight,
    bool fillWindow)
  {
    if (fillWindow)
      return BuildFullWindow(backBufferWidth, backBufferHeight);
    return BuildIntegerScale(
      backBufferWidth, backBufferHeight, internalWidth, internalHeight);
  }

  private static Rectangle BuildFullWindow(int width, int height)
  {
    return new Rectangle(0, 0, width, height);
  }

  private static Rectangle BuildIntegerScale(
    int backBufferWidth,
    int backBufferHeight,
    int internalWidth,
    int internalHeight)
  {
    int scale = ResolveIntegerScale(
      backBufferWidth, backBufferHeight, internalWidth, internalHeight);
    int dw = internalWidth * scale;
    int dh = internalHeight * scale;
    int x = (backBufferWidth - dw) / 2;
    int y = (backBufferHeight - dh) / 2;
    return new Rectangle(x, y, dw, dh);
  }

  private static int ResolveIntegerScale(
    int backBufferWidth,
    int backBufferHeight,
    int internalWidth,
    int internalHeight)
  {
    int scaleX = backBufferWidth / internalWidth;
    int scaleY = backBufferHeight / internalHeight;
    return System.Math.Max(1, System.Math.Min(scaleX, scaleY));
  }
}
