using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 扫描农夫纹理单列的不透明像素包围盒。
/// </summary>
internal static class FarmerTextureColumnOpaqueBoundsScanner
{
  /// <summary>
  /// 扫描列内不透明区域。
  /// </summary>
  /// <param name="pixels">全图像素。</param>
  /// <param name="textureWidth">纹理宽。</param>
  /// <param name="columnIndex">列索引。</param>
  /// <param name="columnWidth">列宽。</param>
  /// <returns>包围盒；无像素时 null。</returns>
  internal static FarmerTextureColumnOpaqueBounds? Scan(
    Color[] pixels,
    int textureWidth,
    int columnIndex,
    int columnWidth)
  {
    int x0 = columnIndex * columnWidth;
    return ScanColumn(pixels, textureWidth, x0, columnWidth);
  }

  private static FarmerTextureColumnOpaqueBounds? ScanColumn(
    Color[] pixels,
    int textureWidth,
    int x0,
    int columnWidth)
  {
    int minX = int.MaxValue;
    int minY = int.MaxValue;
    int maxX = int.MinValue;
    int maxY = int.MinValue;
    bool any = AccumulateBounds(
      pixels, textureWidth, x0, columnWidth,
      ref minX, ref minY, ref maxX, ref maxY);
    if (!any)
      return null;
    return new FarmerTextureColumnOpaqueBounds(minX, minY, maxX, maxY);
  }

  private static bool AccumulateBounds(
    Color[] pixels,
    int textureWidth,
    int x0,
    int columnWidth,
    ref int minX,
    ref int minY,
    ref int maxX,
    ref int maxY)
  {
    bool any = false;
    for (int y = 0; y < pixels.Length / textureWidth; y++)
    {
      for (int x = x0; x < x0 + columnWidth; x++)
      {
        if (pixels[y * textureWidth + x].A == 0)
          continue;
        any = true;
        UpdateBounds(x, y, ref minX, ref minY, ref maxX, ref maxY);
      }
    }
    return any;
  }

  private static void UpdateBounds(
    int x, int y, ref int minX, ref int minY, ref int maxX, ref int maxY)
  {
    if (x < minX) minX = x;
    if (y < minY) minY = y;
    if (x > maxX) maxX = x;
    if (y > maxY) maxY = y;
  }
}
