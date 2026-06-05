using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 判定建筑源矩形底行是否为贴图内近白地皮留白（非真实地基）。
/// </summary>
public static class BuildingSpriteGroundBleedRowChecker
{
  /// <summary>
  /// 行内不透明像素是否以近白地皮为主。
  /// </summary>
  /// <param name="pixels">源矩形像素。</param>
  /// <param name="width">宽。</param>
  /// <param name="y">行索引。</param>
  /// <returns>是否地皮留白行。</returns>
  public static bool IsGroundBleedRow(Color[] pixels, int width, int y)
  {
    int opaque = 0;
    int bleed = 0;
    for (int x = 0; x < width; x++)
    {
      var color = pixels[y * width + x];
      if (!BuildingSpriteOpaqueChecker.IsOpaque(color))
        continue;
      opaque++;
      if (IsNearWhiteBleedPixel(color))
        bleed++;
    }

    if (opaque == 0)
      return false;
    float ratio = bleed / (float)opaque;
    return ratio >= NewcomerVillageBuildingShadowSpriteConfig.GroundBleedMajorityRatio;
  }

  private static bool IsNearWhiteBleedPixel(Color color)
  {
    int min = NewcomerVillageBuildingShadowSpriteConfig.GroundBleedMinChannel;
    return color.R >= min && color.G >= min && color.B >= min;
  }
}
