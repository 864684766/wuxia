using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Core.UI;

/// <summary>
/// 用 1×1 贴图绘制 3×5 像素数字。
/// </summary>
public static class PixelDigitDrawer
{
  /// <summary>单数字点阵宽度（像素）。</summary>
  public const int DigitWidth = 3;

  /// <summary>单数字点阵高度（像素）。</summary>
  public const int DigitHeight = 5;

  /// <summary>
  /// 绘制单个数字。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="x">左上角 X。</param>
  /// <param name="y">左上角 Y。</param>
  /// <param name="digit">数字 0–9。</param>
  /// <param name="color">颜色。</param>
  /// <param name="scale">放大倍数。</param>
  public static void DrawDigit(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int x,
    int y,
    int digit,
    Color color,
    int scale)
  {
    var rows = PixelDigitPatterns.GetRows(digit);
    DrawRows(spriteBatch, pixel, x, y, rows, color, scale);
  }

  /// <summary>
  /// 绘制非负整数（最多指定位数）。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="x">起始 X。</param>
  /// <param name="y">起始 Y。</param>
  /// <param name="value">数值。</param>
  /// <param name="digits">显示位数（前导零）。</param>
  /// <param name="color">颜色。</param>
  /// <param name="scale">放大倍数。</param>
  /// <returns>绘制结束后的 X。</returns>
  public static int DrawNumber(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int x,
    int y,
    int value,
    int digits,
    Color color,
    int scale)
  {
    int cursor = x;
    int divisor = Pow10(digits - 1);
    for (int i = 0; i < digits; i++)
    {
      int digit = (value / divisor) % 10;
      DrawDigit(spriteBatch, pixel, cursor, y, digit, color, scale);
      cursor += (DigitWidth + 1) * scale;
      divisor = System.Math.Max(1, divisor / 10);
    }
    return cursor;
  }

  private static int Pow10(int exp)
  {
    int result = 1;
    for (int i = 0; i < exp; i++)
      result *= 10;
    return result;
  }

  private static void DrawRows(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int x,
    int y,
    byte[] rows,
    Color color,
    int scale)
  {
    for (int row = 0; row < rows.Length; row++)
    {
      for (int col = 0; col < DigitWidth; col++)
      {
        if ((rows[row] & (1 << (DigitWidth - 1 - col))) == 0)
          continue;
        var rect = new Rectangle(
          x + col * scale,
          y + row * scale,
          scale,
          scale);
        spriteBatch.Draw(pixel, rect, color);
      }
    }
  }
}
