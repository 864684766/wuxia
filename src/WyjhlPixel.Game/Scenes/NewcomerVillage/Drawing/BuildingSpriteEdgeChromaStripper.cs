using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 清除贴边浅灰/低饱和色度像素（非纯白描边）。
/// </summary>
public static class BuildingSpriteEdgeChromaStripper
{
  /// <summary>
  /// 执行色度边缘清除。
  /// </summary>
  /// <param name="pixels">像素数组。</param>
  /// <param name="width">纹理宽。</param>
  /// <param name="height">纹理高。</param>
  public static void Strip(Color[] pixels, int width, int height)
  {
    var copy = (Color[])pixels.Clone();
    for (int y = 0; y < height; y++)
    {
      for (int x = 0; x < width; x++)
        TryStrip(pixels, copy, width, height, x, y);
    }
  }

  private static void TryStrip(
    Color[] pixels,
    Color[] copy,
    int width,
    int height,
    int x,
    int y)
  {
    int i = y * width + x;
    if (!ShouldStrip(copy, width, height, x, y))
      return;
    pixels[i] = Color.Transparent;
  }

  private static bool ShouldStrip(
    Color[] copy,
    int width,
    int height,
    int x,
    int y)
  {
    var c = copy[y * width + x];
    if (c.A == 0 || !IsChromaFringe(c))
      return false;
    return HasTransparentNeighbor(copy, width, height, x, y);
  }

  private static bool IsChromaFringe(Color color)
  {
    int minRgb = System.Math.Min(color.R, System.Math.Min(color.G, color.B));
    int spread = System.Math.Max(color.R, System.Math.Max(color.G, color.B)) - minRgb;
    return minRgb >= NewcomerVillageBuildingSpriteAlphaKeyConfig.ChromaEdgeMinChannel
      && spread <= NewcomerVillageBuildingSpriteAlphaKeyConfig.ChromaEdgeMaxSaturation;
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
