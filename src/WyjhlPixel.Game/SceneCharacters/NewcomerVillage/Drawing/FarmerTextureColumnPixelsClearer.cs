using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 清空农夫纹理指定列像素。
/// </summary>
internal static class FarmerTextureColumnPixelsClearer
{
  /// <summary>
  /// 将列设为透明。
  /// </summary>
  /// <param name="pixels">全图像素。</param>
  /// <param name="textureWidth">纹理宽。</param>
  /// <param name="columnIndex">列索引。</param>
  /// <param name="columnWidth">列宽。</param>
  internal static void Clear(
    Color[] pixels,
    int textureWidth,
    int columnIndex,
    int columnWidth)
  {
    int x0 = columnIndex * columnWidth;
    int height = pixels.Length / textureWidth;
    for (int y = 0; y < height; y++)
      ClearRow(pixels, textureWidth, x0, columnWidth, y);
  }

  private static void ClearRow(
    Color[] pixels,
    int textureWidth,
    int x0,
    int columnWidth,
    int y)
  {
    for (int x = x0; x < x0 + columnWidth; x++)
      pixels[y * textureWidth + x] = Color.Transparent;
  }
}
