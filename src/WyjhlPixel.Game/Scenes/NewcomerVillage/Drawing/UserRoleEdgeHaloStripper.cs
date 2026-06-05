using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 清除 UserRole 贴图边缘残留近白描边（仅相邻透明像素）。
/// </summary>
public static class UserRoleEdgeHaloStripper
{
  /// <summary>
  /// 对像素数组执行描边清除。
  /// </summary>
  /// <param name="pixels">像素数组。</param>
  /// <param name="width">纹理宽度。</param>
  /// <param name="height">纹理高度。</param>
  public static void Strip(Color[] pixels, int width, int height)
  {
    Strip(
      pixels,
      width,
      height,
      UserRoleSpriteAlphaKeyConfig.HaloStripMinChannel,
      UserRoleSpriteAlphaKeyConfig.MaxBackgroundSaturation);
  }

  /// <summary>
  /// 使用自定义阈值清除近白描边。
  /// </summary>
  public static void Strip(
    Color[] pixels,
    int width,
    int height,
    byte haloMinChannel,
    int maxSaturation)
  {
    var copy = (Color[])pixels.Clone();
    for (int y = 0; y < height; y++)
    {
      for (int x = 0; x < width; x++)
      {
        int i = y * width + x;
        if (!ShouldStrip(copy, width, height, x, y, haloMinChannel, maxSaturation))
          continue;
        pixels[i] = Color.Transparent;
      }
    }
  }

  private static bool ShouldStrip(
    Color[] pixels,
    int width,
    int height,
    int x,
    int y,
    byte haloMinChannel,
    int maxSaturation)
  {
    var c = pixels[y * width + x];
    if (c.A == 0 || !IsNearWhiteHalo(c, haloMinChannel, maxSaturation))
      return false;
    return HasTransparentNeighbor(pixels, width, height, x, y);
  }

  private static bool IsNearWhiteHalo(
    Color color,
    byte haloMinChannel,
    int maxSaturation)
  {
    int minRgb = System.Math.Min(color.R, System.Math.Min(color.G, color.B));
    int spread = System.Math.Max(color.R, System.Math.Max(color.G, color.B)) - minRgb;
    return minRgb >= haloMinChannel && spread <= maxSaturation;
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
