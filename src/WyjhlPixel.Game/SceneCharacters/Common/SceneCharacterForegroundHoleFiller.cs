using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 填补光晕剥离后残留在角色内部的透明小孔。
/// </summary>
public static class SceneCharacterForegroundHoleFiller
{
  private const int MaxPasses = 8;
  private const int MinOpaqueNeighbors = 3;

  /// <summary>
  /// 对透明像素：若被至少 <see cref="MinOpaqueNeighbors"/> 个不透明邻居包围，则用邻居均值填色。
  /// </summary>
  public static void Fill(Color[] pixels, int width, int height)
  {
    Fill(pixels, width, height, authorTransparent: null);
  }

  /// <summary>
  /// 填孔时跳过 <paramref name="authorTransparent"/> 标记的像素（原图手绘透明缝）。
  /// </summary>
  public static void Fill(
    Color[] pixels,
    int width,
    int height,
    bool[]? authorTransparent)
  {
    for (int pass = 0; pass < MaxPasses; pass++)
    {
      var copy = (Color[])pixels.Clone();
      bool changed = false;
      for (int y = 1; y < height - 1; y++)
      {
        for (int x = 1; x < width - 1; x++)
        {
          int i = y * width + x;
          if (copy[i].A != 0)
            continue;
          if (SceneCharacterAuthorTransparencyPreserver.IsAuthorTransparent(
              authorTransparent, i))
            continue;
          if (!TryAverageOpaqueNeighbors(copy, width, x, y, out var fill))
            continue;
          pixels[i] = fill;
          changed = true;
        }
      }

      if (!changed)
        break;
    }
  }

  private static bool TryAverageOpaqueNeighbors(
    Color[] pixels,
    int width,
    int x,
    int y,
    out Color fill)
  {
    int rSum = 0;
    int gSum = 0;
    int bSum = 0;
    int count = 0;
    AccumulateNeighbor(pixels, width, x + 1, y, ref rSum, ref gSum, ref bSum, ref count);
    AccumulateNeighbor(pixels, width, x - 1, y, ref rSum, ref gSum, ref bSum, ref count);
    AccumulateNeighbor(pixels, width, x, y + 1, ref rSum, ref gSum, ref bSum, ref count);
    AccumulateNeighbor(pixels, width, x, y - 1, ref rSum, ref gSum, ref bSum, ref count);
    if (count < MinOpaqueNeighbors)
    {
      fill = Color.Transparent;
      return false;
    }

    fill = new Color(
      (byte)(rSum / count),
      (byte)(gSum / count),
      (byte)(bSum / count),
      (byte)255);
    return true;
  }

  private static void AccumulateNeighbor(
    Color[] pixels,
    int width,
    int x,
    int y,
    ref int rSum,
    ref int gSum,
    ref int bSum,
    ref int count)
  {
    int i = y * width + x;
    var c = pixels[i];
    if (c.A == 0)
      return;
    rSum += c.R;
    gSum += c.G;
    bSum += c.B;
    count++;
  }
}
