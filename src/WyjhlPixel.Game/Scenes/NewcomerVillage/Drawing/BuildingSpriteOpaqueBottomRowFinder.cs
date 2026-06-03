using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 扫描建筑源矩形内最低不透明行（相对源矩形顶部）。
/// </summary>
public static class BuildingSpriteOpaqueBottomRowFinder
{
  /// <summary>
  /// 查找最低不透明行索引。
  /// </summary>
  /// <param name="texture">建筑纹理（与绘制相同）。</param>
  /// <param name="source">源矩形。</param>
  /// <returns>行索引；无像素时返回 source.Height - 1。</returns>
  public static int Find(Texture2D texture, Rectangle source)
  {
    var pixels = ReadRegion(texture, source);
    return ScanBottomRow(pixels, source.Width, source.Height);
  }

  private static Color[] ReadRegion(Texture2D texture, Rectangle source)
  {
    var buffer = new Color[source.Width * source.Height];
    texture.GetData(0, source, buffer, 0, buffer.Length);
    return buffer;
  }

  private static int ScanBottomRow(Color[] pixels, int width, int height)
  {
    for (int y = height - 1; y >= 0; y--)
    {
      if (RowHasOpaque(pixels, width, y))
        return y;
    }
    return height - 1;
  }

  private static bool RowHasOpaque(Color[] pixels, int width, int y)
  {
    for (int x = 0; x < width; x++)
    {
      if (BuildingSpriteOpaqueChecker.IsOpaque(pixels[y * width + x]))
        return true;
    }
    return false;
  }
}
