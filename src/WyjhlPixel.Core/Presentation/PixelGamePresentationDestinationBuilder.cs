using Microsoft.Xna.Framework;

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
  /// <param name="fillWindow">为 true 时铺满窗口（无黑边）；否则整数倍居中。</param>
  /// <returns>目标矩形。</returns>
  public static Rectangle Build(
    int backBufferWidth,
    int backBufferHeight,
    int internalWidth,
    int internalHeight,
    bool fillWindow)
  {
    if (fillWindow)
      return PixelGamePresentationFillWindowBuilder.Build(
        backBufferWidth, backBufferHeight);
    return PixelGamePresentationLetterboxBuilder.Build(
      backBufferWidth, backBufferHeight, internalWidth, internalHeight);
  }
}
