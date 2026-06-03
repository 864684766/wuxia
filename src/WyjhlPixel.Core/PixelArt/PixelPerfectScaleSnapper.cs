using System;

namespace WyjhlPixel.Core.PixelArt;

/// <summary>
/// 将缩放比吸附为 1/n 或整数 n，保证最近邻采样不产生模糊。
/// </summary>
public static class PixelPerfectScaleSnapper
{
  /// <summary>
  /// 吸附缩放比：放大取整，缩小取 1/整数。
  /// </summary>
  /// <param name="scale">原始缩放。</param>
  /// <returns>像素对齐后的缩放。</returns>
  public static float Snap(float scale)
  {
    if (scale >= 1f)
      return MathF.Max(1f, MathF.Floor(scale));
    int divisor = Math.Max(1, (int)MathF.Ceiling(1f / scale - 0.0001f));
    return 1f / divisor;
  }
}
