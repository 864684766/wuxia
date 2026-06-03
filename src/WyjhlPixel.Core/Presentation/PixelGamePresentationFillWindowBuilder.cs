using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Presentation;

/// <summary>
/// 将离屏逻辑画面拉伸铺满后备缓冲（无黑边）。
/// </summary>
public static class PixelGamePresentationFillWindowBuilder
{
  /// <summary>
  /// 构建铺满窗口的目标矩形。
  /// </summary>
  /// <param name="backBufferWidth">后备缓冲宽。</param>
  /// <param name="backBufferHeight">后备缓冲高。</param>
  /// <returns>目标矩形。</returns>
  public static Rectangle Build(int backBufferWidth, int backBufferHeight)
  {
    return new Rectangle(0, 0, backBufferWidth, backBufferHeight);
  }
}
