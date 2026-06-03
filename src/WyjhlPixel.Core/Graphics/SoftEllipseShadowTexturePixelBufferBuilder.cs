using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Graphics;

/// <summary>
/// 构建软椭圆阴影像素缓冲。
/// </summary>
public static class SoftEllipseShadowTexturePixelBufferBuilder
{
  /// <summary>
  /// 生成 RGBA 像素数组（黑 + 渐变 Alpha）。
  /// </summary>
  /// <param name="width">贴图宽。</param>
  /// <param name="height">贴图高。</param>
  /// <returns>像素数组。</returns>
  public static Color[] Build(int width, int height)
  {
    var pixels = new Color[width * height];
    FillPixels(pixels, width, height);
    return pixels;
  }

  private static void FillPixels(Color[] pixels, int width, int height)
  {
    for (int y = 0; y < height; y++)
    {
      for (int x = 0; x < width; x++)
        SetPixel(pixels, width, height, x, y);
    }
  }

  private static void SetPixel(
    Color[] pixels,
    int width,
    int height,
    int x,
    int y)
  {
    byte a = SoftEllipseShadowTextureAlphaSampler.Sample(x, y, width, height);
    pixels[y * width + x] = new Color((byte)0, (byte)0, (byte)0, a);
  }
}
