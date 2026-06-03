namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 判断像素是否落在指定列范围内。
/// </summary>
internal static class FarmerTextureColumnPixelBoundsChecker
{
  /// <summary>
  /// 是否在列内。
  /// </summary>
  /// <param name="x">纹理 X。</param>
  /// <param name="y">纹理 Y。</param>
  /// <param name="textureWidth">纹理宽。</param>
  /// <param name="textureHeight">纹理高。</param>
  /// <param name="columnIndex">列索引。</param>
  /// <param name="columnWidth">列宽。</param>
  /// <returns>是否有效。</returns>
  internal static bool IsInside(
    int x,
    int y,
    int textureWidth,
    int textureHeight,
    int columnIndex,
    int columnWidth)
  {
    if (y < 0 || y >= textureHeight)
      return false;
    int x0 = columnIndex * columnWidth;
    return x >= x0 && x < x0 + columnWidth;
  }
}
