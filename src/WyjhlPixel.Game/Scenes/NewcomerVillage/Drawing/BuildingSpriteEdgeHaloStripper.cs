using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 清除建筑精灵边缘残留近白描边（仅相邻透明像素）。
/// </summary>
public static class BuildingSpriteEdgeHaloStripper
{
  /// <summary>
  /// 对像素数组执行描边清除。
  /// </summary>
  /// <param name="pixels">像素数组。</param>
  /// <param name="width">纹理宽度。</param>
  /// <param name="height">纹理高度。</param>
  public static void Strip(Color[] pixels, int width, int height)
  {
    var copy = (Color[])pixels.Clone();
    for (int y = 0; y < height; y++)
    {
      for (int x = 0; x < width; x++)
        TryStripPixel(pixels, copy, width, height, x, y);
    }
  }

  private static void TryStripPixel(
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
    Color[] pixels,
    int width,
    int height,
    int x,
    int y)
  {
    var c = pixels[y * width + x];
    if (c.A == 0 || !IsNearWhiteHalo(c))
      return false;
    return HasTransparentNeighbor(pixels, width, height, x, y);
  }

  private static bool IsNearWhiteHalo(Color color)
  {
    int minRgb = System.Math.Min(color.R, System.Math.Min(color.G, color.B));
    int spread = System.Math.Max(color.R, System.Math.Max(color.G, color.B)) - minRgb;
    return minRgb >= NewcomerVillageBuildingSpriteAlphaKeyConfig.HaloStripMinChannel
      && spread <= NewcomerVillageBuildingSpriteAlphaKeyConfig.HaloMaxSaturation;
  }

  private static bool HasTransparentNeighbor(
    Color[] pixels,
    int width,
    int height,
    int x,
    int y)
  {
    return IsTransparentAt(pixels, width, height, x + 1, y)
      || IsTransparentAt(pixels, width, height, x - 1, y)
      || IsTransparentAt(pixels, width, height, x, y + 1)
      || IsTransparentAt(pixels, width, height, x, y - 1);
  }

  private static bool IsTransparentAt(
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
