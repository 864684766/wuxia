using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 将列内不透明像素按偏移写入目标缓冲。
/// </summary>
internal static class FarmerTextureColumnPixelsShifter
{
  /// <summary>
  /// 平移列像素。
  /// </summary>
  /// <param name="source">源像素。</param>
  /// <param name="dest">目标像素。</param>
  /// <param name="textureWidth">纹理宽。</param>
  /// <param name="textureHeight">纹理高。</param>
  /// <param name="columnIndex">列索引。</param>
  /// <param name="columnWidth">列宽。</param>
  /// <param name="offset">偏移。</param>
  internal static void Shift(
    Color[] source,
    Color[] dest,
    int textureWidth,
    int textureHeight,
    int columnIndex,
    int columnWidth,
    Point offset)
  {
    int x0 = columnIndex * columnWidth;
    for (int y = 0; y < textureHeight; y++)
    {
      for (int x = x0; x < x0 + columnWidth; x++)
        TryCopy(source, dest, textureWidth, textureHeight, columnIndex, columnWidth, x, y, offset);
    }
  }

  private static void TryCopy(
    Color[] source,
    Color[] dest,
    int textureWidth,
    int textureHeight,
    int columnIndex,
    int columnWidth,
    int x,
    int y,
    Point offset)
  {
    Color c = source[y * textureWidth + x];
    if (c.A == 0)
      return;
    int nx = x + offset.X;
    int ny = y + offset.Y;
    if (!FarmerTextureColumnPixelBoundsChecker.IsInside(
          nx, ny, textureWidth, textureHeight, columnIndex, columnWidth))
      return;
    dest[ny * textureWidth + nx] = c;
  }
}
