using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Presentation;

/// <summary>
/// 整数倍居中呈现（可能留黑边，不拉伸糊屏）。
/// </summary>
public static class PixelGamePresentationLetterboxBuilder
{
  /// <summary>
  /// 构建居中整数倍目标矩形。
  /// </summary>
  /// <param name="backBufferWidth">后备缓冲宽。</param>
  /// <param name="backBufferHeight">后备缓冲高。</param>
  /// <param name="internalWidth">逻辑宽。</param>
  /// <param name="internalHeight">逻辑高。</param>
  /// <returns>目标矩形。</returns>
  public static Rectangle Build(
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
