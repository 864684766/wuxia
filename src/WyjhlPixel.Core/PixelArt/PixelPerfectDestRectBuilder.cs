using System;
using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.PixelArt;

/// <summary>
/// 根据底部中心点与整数目标矩形计算绘制区域。
/// </summary>
public static class PixelPerfectDestRectBuilder
{
  /// <summary>
  /// 由底部中心与宽高构建整数目标矩形。
  /// </summary>
  /// <param name="bottomCenter">屏幕底部中心。</param>
  /// <param name="width">目标宽。</param>
  /// <param name="height">目标高。</param>
  /// <returns>整数像素矩形。</returns>
  public static Rectangle FromBottomCenter(Vector2 bottomCenter, int width, int height)
  {
    int x = (int)MathF.Round(bottomCenter.X - width * 0.5f);
    int y = (int)MathF.Round(bottomCenter.Y - height);
    return new Rectangle(x, y, width, height);
  }

  /// <summary>
  /// 由左上角与宽高构建整数目标矩形。
  /// </summary>
  /// <param name="topLeft">屏幕左上角。</param>
  /// <param name="width">目标宽。</param>
  /// <param name="height">目标高。</param>
  /// <returns>整数像素矩形。</returns>
  public static Rectangle FromTopLeft(Vector2 topLeft, int width, int height)
  {
    int x = (int)MathF.Round(topLeft.X);
    int y = (int)MathF.Round(topLeft.Y);
    return new Rectangle(x, y, width, height);
  }
}
