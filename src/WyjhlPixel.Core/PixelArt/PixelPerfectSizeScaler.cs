using WyjhlPixel.Core.PixelArt;

namespace WyjhlPixel.Core.PixelArt;

/// <summary>
/// 按像素对齐规则计算目标尺寸。
/// </summary>
public static class PixelPerfectSizeScaler
{
  /// <summary>
  /// 将源像素尺寸按吸附后的缩放比转为整数目标尺寸。
  /// </summary>
  /// <param name="sourceSize">源宽或高。</param>
  /// <param name="scale">缩放比。</param>
  /// <returns>目标宽或高（至少 1）。</returns>
  public static int Scale(int sourceSize, float scale)
  {
    float snapped = PixelPerfectScaleSnapper.Snap(scale);
    if (IsHalfScale(snapped))
      return Math.Max(1, sourceSize / 2);
    if (IsUnitScale(snapped))
      return sourceSize;
    return Math.Max(1, (int)Math.Round(sourceSize * snapped));
  }

  private static bool IsHalfScale(float scale)
  {
    return Math.Abs(scale - 0.5f) < 0.001f;
  }

  private static bool IsUnitScale(float scale)
  {
    return Math.Abs(scale - 1f) < 0.001f;
  }
}
