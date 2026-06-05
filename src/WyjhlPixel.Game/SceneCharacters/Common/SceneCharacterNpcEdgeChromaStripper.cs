using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 清除 NPC 贴边浅灰/低饱和色度像素（254 白边剥除后的灰抗锯齿）。
/// </summary>
public static class SceneCharacterNpcEdgeChromaStripper
{
  /// <summary>
  /// 执行色度边缘清除。
  /// </summary>
  public static void Strip(
    Color[] pixels,
    int width,
    int height,
    byte minChannel,
    int maxSaturation)
  {
    var copy = (Color[])pixels.Clone();
    for (int y = 0; y < height; y++)
    {
      for (int x = 0; x < width; x++)
        TryStrip(pixels, copy, width, height, x, y, minChannel, maxSaturation);
    }
  }

  private static void TryStrip(
    Color[] pixels,
    Color[] copy,
    int width,
    int height,
    int x,
    int y,
    byte minChannel,
    int maxSaturation)
  {
    int i = y * width + x;
    if (!ShouldStrip(copy, width, height, x, y, minChannel, maxSaturation))
      return;
    pixels[i] = Color.Transparent;
  }

  private static bool ShouldStrip(
    Color[] copy,
    int width,
    int height,
    int x,
    int y,
    byte minChannel,
    int maxSaturation)
  {
    var c = copy[y * width + x];
    if (c.A == 0 || !IsChromaFringe(c, minChannel, maxSaturation))
      return false;
    return HasTransparentNeighbor(copy, width, height, x, y);
  }

  private static bool IsChromaFringe(
    Color color,
    byte minChannel,
    int maxSaturation)
  {
    int minRgb = System.Math.Min(color.R, System.Math.Min(color.G, color.B));
    int spread = System.Math.Max(color.R, System.Math.Max(color.G, color.B)) - minRgb;
    return minRgb >= minChannel && spread <= maxSaturation;
  }

  private static bool HasTransparentNeighbor(
    Color[] pixels,
    int width,
    int height,
    int x,
    int y)
  {
    return IsTransparent(pixels, width, height, x + 1, y)
      || IsTransparent(pixels, width, height, x - 1, y)
      || IsTransparent(pixels, width, height, x, y + 1)
      || IsTransparent(pixels, width, height, x, y - 1);
  }

  private static bool IsTransparent(
    Color[] pixels,
    int width,
    int height,
    int x,
    int y)
  {
    if (x < 0 || y < 0 || x >= width || y >= height)
      return true;
    return pixels[y * width + x].A == 0;
  }
}
