using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 同一行上两个前景体块之间的缝（如双腿迈开）置透明，避免白底残留。
/// </summary>
public static class SceneCharacterScanlineForegroundGapPuncher
{
  private const int MinGapWidth = 2;

  /// <summary>
  /// 对每行相邻前景 run 之间的列（宽度 ≥ <see cref="MinGapWidth"/>）置透明。
  /// </summary>
  public static void Punch(Color[] pixels, int width, int height)
  {
    for (int y = 0; y < height; y++)
    {
      PunchRow(pixels, width, y);
    }
  }

  private static void PunchRow(Color[] pixels, int width, int row)
  {
    int runStart = -1;
    int prevRunEnd = -1;
    for (int x = 0; x <= width; x++)
    {
      bool foreground = x < width && pixels[row * width + x].A > 0;
      if (foreground)
      {
        if (runStart < 0)
          runStart = x;
        continue;
      }

      if (runStart < 0)
        continue;

      int runEnd = x - 1;
      if (prevRunEnd >= 0)
        PunchGap(pixels, width, row, prevRunEnd + 1, runStart - 1);

      prevRunEnd = runEnd;
      runStart = -1;
    }
  }

  private static void PunchGap(
    Color[] pixels,
    int width,
    int row,
    int gapStart,
    int gapEnd)
  {
    if (gapEnd < gapStart)
      return;
    if (gapEnd - gapStart + 1 < MinGapWidth)
      return;

    for (int x = gapStart; x <= gapEnd; x++)
      pixels[row * width + x] = Color.Transparent;
  }
}
