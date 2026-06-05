using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 扫描建筑源矩形内地基线（跳过贴图底缘近白地皮留白）。
/// </summary>
public static class BuildingSpriteOpaqueBottomRowFinder
{
  /// <summary>
  /// 查找可见地基行索引（相对源矩形顶部）。
  /// </summary>
  /// <param name="texture">建筑纹理（与绘制相同）。</param>
  /// <param name="source">源矩形。</param>
  /// <returns>行索引；无像素时返回 source.Height - 1。</returns>
  public static int Find(Texture2D texture, Rectangle source)
  {
    var pixels = ReadRegion(texture, source);
    return ScanFoundationRow(pixels, source.Width, source.Height);
  }

  private static Color[] ReadRegion(Texture2D texture, Rectangle source)
  {
    var buffer = new Color[source.Width * source.Height];
    texture.GetData(0, source, buffer, 0, buffer.Length);
    return buffer;
  }

  private static int ScanFoundationRow(Color[] pixels, int width, int height)
  {
    for (int y = height - 1; y >= 0; y--)
    {
      if (!IsSubstantialFoundationRow(pixels, width, y))
        continue;
      if (BuildingSpriteGroundBleedRowChecker.IsGroundBleedRow(pixels, width, y))
        continue;
      return y;
    }
    return height - 1;
  }

  private static bool IsSubstantialFoundationRow(Color[] pixels, int width, int y)
  {
    int opaque = 0;
    for (int x = 0; x < width; x++)
    {
      if (BuildingSpriteOpaqueChecker.IsOpaque(pixels[y * width + x]))
        opaque++;
    }

    if (opaque == 0)
      return false;
    float ratio = opaque / (float)width;
    return ratio >= NewcomerVillageBuildingShadowSpriteConfig
      .FoundationRowMinOpaqueCoverageRatio;
  }
}
