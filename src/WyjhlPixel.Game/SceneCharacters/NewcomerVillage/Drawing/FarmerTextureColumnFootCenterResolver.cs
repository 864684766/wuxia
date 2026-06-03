using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 解析列内脚点中心（底边不透明行）。
/// </summary>
internal static class FarmerTextureColumnFootCenterResolver
{
  /// <summary>
  /// 解析脚点像素坐标。
  /// </summary>
  /// <param name="pixels">全图像素。</param>
  /// <param name="textureWidth">纹理宽。</param>
  /// <param name="bounds">包围盒。</param>
  /// <returns>脚点 (X,Y)。</returns>
  internal static Point Resolve(
    Color[] pixels,
    int textureWidth,
    FarmerTextureColumnOpaqueBounds bounds)
  {
    int y = bounds.FootY;
    int minX = bounds.MaxX;
    int maxX = bounds.MinX;
    ScanFootRow(pixels, textureWidth, y, bounds, ref minX, ref maxX);
    int footX = (minX + maxX) / 2;
    return new Point(footX, y);
  }

  private static void ScanFootRow(
    Color[] pixels,
    int textureWidth,
    int y,
    FarmerTextureColumnOpaqueBounds bounds,
    ref int minX,
    ref int maxX)
  {
    minX = bounds.MaxX;
    maxX = bounds.MinX;
    for (int x = bounds.MinX; x <= bounds.MaxX; x++)
    {
      if (pixels[y * textureWidth + x].A == 0)
        continue;
      if (x < minX) minX = x;
      if (x > maxX) maxX = x;
    }
  }
}
