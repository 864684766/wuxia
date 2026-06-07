using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 道士须发区按簇填平透明缝（去边后修复头部/胡须透底，不跨帧）。
/// </summary>
internal static class SceneCharacterTaoistWhiteHairCoalescer
{
  private const byte SpeckleMinRed = 220;
  private const byte SpeckleMinGreen = 100;
  private const byte SpeckleMaxMinChannel = 248;
  private const int GreenDominanceRedDelta = 18;
  private const int GreenDominanceBlueDelta = 12;
  private const byte DarkPixelMaxChannel = 80;
  private const int WhiteHairRunGapPixels = 3;

  internal static void Coalesce(Color[] pixels, int width, int height)
  {
    int headLimit = System.Math.Max(
      1,
      height * 2 / 3);
    for (int y = 0; y < headLimit; y++)
      CoalesceRow(pixels, width, y);
  }

  private static void CoalesceRow(Color[] pixels, int width, int y)
  {
    var whiteColumns = new System.Collections.Generic.List<int>();
    for (int x = 0; x < width; x++)
    {
      if (SceneCharacterTaoistWhiteHairRules.IsWhiteHairFamily(pixels[y * width + x]))
        whiteColumns.Add(x);
    }

    if (whiteColumns.Count < 2)
      return;

    int runStart = 0;
    for (int i = 1; i <= whiteColumns.Count; i++)
    {
      bool endRun = i == whiteColumns.Count
        || whiteColumns[i] - whiteColumns[i - 1] > WhiteHairRunGapPixels;
      if (!endRun)
        continue;
      if (i - runStart >= 2)
      {
        CoalesceSpan(
          pixels,
          width,
          y,
          whiteColumns[runStart],
          whiteColumns[i - 1]);
      }

      runStart = i;
    }
  }

  private static void CoalesceSpan(
    Color[] pixels,
    int width,
    int y,
    int left,
    int right)
  {
    for (int x = left; x <= right; x++)
    {
      int i = y * width + x;
      var c = pixels[i];
      if (c.A == 0)
      {
        pixels[i] = Color.White;
        continue;
      }

      if (ShouldNormalizeSpeckleToWhite(c))
        pixels[i] = Color.White;
    }
  }

  private static bool ShouldNormalizeSpeckleToWhite(Color color)
  {
    if (color.G > color.R + GreenDominanceRedDelta
      && color.G > color.B + GreenDominanceBlueDelta)
      return false;
    int minRgb = System.Math.Min(color.R, System.Math.Min(color.G, color.B));
    if (System.Math.Max(color.R, System.Math.Max(color.G, color.B)) < DarkPixelMaxChannel)
      return false;
    return color.R >= SpeckleMinRed
      && color.G >= SpeckleMinGreen
      && minRgb < SpeckleMaxMinChannel;
  }
}
