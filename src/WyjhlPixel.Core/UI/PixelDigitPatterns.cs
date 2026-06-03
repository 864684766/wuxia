namespace WyjhlPixel.Core.UI;

/// <summary>
/// 3×5 像素数字点阵（每行 3 bit，5 行）。
/// </summary>
public static class PixelDigitPatterns
{
  /// <summary>数字 0–9 的点阵行掩码。</summary>
  public static readonly byte[] Digit0 = { 7, 5, 5, 5, 7 };

  /// <summary>数字 1 点阵。</summary>
  public static readonly byte[] Digit1 = { 2, 6, 2, 2, 7 };

  /// <summary>数字 2 点阵。</summary>
  public static readonly byte[] Digit2 = { 7, 1, 7, 4, 7 };

  /// <summary>数字 3 点阵。</summary>
  public static readonly byte[] Digit3 = { 7, 1, 7, 1, 7 };

  /// <summary>数字 4 点阵。</summary>
  public static readonly byte[] Digit4 = { 5, 5, 7, 1, 1 };

  /// <summary>数字 5 点阵。</summary>
  public static readonly byte[] Digit5 = { 7, 4, 7, 1, 7 };

  /// <summary>数字 6 点阵。</summary>
  public static readonly byte[] Digit6 = { 7, 4, 7, 5, 7 };

  /// <summary>数字 7 点阵。</summary>
  public static readonly byte[] Digit7 = { 7, 1, 1, 1, 1 };

  /// <summary>数字 8 点阵。</summary>
  public static readonly byte[] Digit8 = { 7, 5, 7, 5, 7 };

  /// <summary>数字 9 点阵。</summary>
  public static readonly byte[] Digit9 = { 7, 5, 7, 1, 7 };

  /// <summary>
  /// 取数字点阵。
  /// </summary>
  /// <param name="digit">数字 0–9。</param>
  /// <returns>五行掩码；无效数字返回 0 点阵。</returns>
  public static byte[] GetRows(int digit)
  {
    return digit switch
    {
      0 => Digit0,
      1 => Digit1,
      2 => Digit2,
      3 => Digit3,
      4 => Digit4,
      5 => Digit5,
      6 => Digit6,
      7 => Digit7,
      8 => Digit8,
      9 => Digit9,
      _ => Digit0,
    };
  }
}
