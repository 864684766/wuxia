using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 剔除贴边半透明像素（灰边主要来源）。
/// </summary>
public static class BuildingSpriteEdgeAlphaStripper
{
  /// <summary>
  /// 执行半透明边缘清除。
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
    var c = copy[i];
    if (!ShouldStrip(c, copy, width, height, x, y))
      return;
    pixels[i] = Color.Transparent;
  }

  private static bool ShouldStrip(
    Color c,
    Color[] pixels,
    int width,
    int height,
    int x,
    int y)
  {
    if (c.A == 0)
      return false;
    if (c.A >= NewcomerVillageBuildingSpriteAlphaKeyConfig.FringeMaxAlpha)
      return false;
    return HasTransparentNeighbor(pixels, width, height, x, y);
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
