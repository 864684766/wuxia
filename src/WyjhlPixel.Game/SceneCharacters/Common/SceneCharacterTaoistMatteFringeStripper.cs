using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 道士 S100 加载时边缘清理（仅内存纹理，不修改 PNG）：半透明 fringe + 近白/浅绿 matte。
/// </summary>
internal static class SceneCharacterTaoistMatteFringeStripper
{
  private const int NeutralSpreadMax = 6;
  private const byte MinLuminance = 80;
  private const int GreenFringeMaxSpread = 70;
  private const byte WarmFringeMinChannel = 170;
  private const int WarmFringeMaxSpread = 55;
  private const int PassCount = 6;

  internal static void Strip(Color[] pixels, int width, int height)
  {
    for (int pass = 0; pass < PassCount; pass++)
    {
      var copy = (Color[])pixels.Clone();
      bool changed = false;
      for (int y = 0; y < height; y++)
      {
        for (int x = 0; x < width; x++)
        {
          int i = y * width + x;
          if (!ShouldStrip(copy, width, height, x, y))
            continue;
          pixels[i] = Color.Transparent;
          changed = true;
        }
      }

      if (!changed)
        break;
    }
  }

  private static bool ShouldStrip(
    Color[] pixels,
    int width,
    int height,
    int x,
    int y)
  {
    var c = pixels[y * width + x];
    if (c.A == 0 || SceneCharacterTaoistWhiteHairRules.IsWhiteHairFamily(c))
      return false;
    if (!IsColoredMatteFringe(c))
      return false;
    return HasTransparentNeighbor(pixels, width, height, x, y);
  }

  private static bool IsColoredMatteFringe(Color color)
  {
    int minRgb = System.Math.Min(color.R, System.Math.Min(color.G, color.B));
    int spread = System.Math.Max(color.R, System.Math.Max(color.G, color.B)) - minRgb;
    if (spread <= NeutralSpreadMax || minRgb < MinLuminance)
      return false;
    if (color.G >= color.R
      && color.G >= color.B
      && spread <= GreenFringeMaxSpread)
      return true;
    return minRgb >= WarmFringeMinChannel && spread <= WarmFringeMaxSpread;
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
