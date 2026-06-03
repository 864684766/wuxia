using System;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 建筑精灵表单像素抠图（硬边 Alpha，减少灰边）。
/// </summary>
public static class BuildingPixelAlphaKeyEvaluator
{
  /// <summary>
  /// 去除灰白底并收窄半透明过渡。
  /// </summary>
  /// <param name="c">原始颜色。</param>
  /// <returns>处理后的颜色。</returns>
  public static Color Evaluate(Color c)
  {
    if (!ShouldKey(c, out int minRgb))
      return c;
    byte alpha = ComputeAlpha(minRgb);
    if (alpha == 0)
      return Color.Transparent;
    return new Color(c.R, c.G, c.B, alpha);
  }

  private static bool ShouldKey(Color c, out int minRgb)
  {
    minRgb = Math.Min(c.R, Math.Min(c.G, c.B));
    int spread = MaxChannel(c) - minRgb;
    bool isGray = spread <= NewcomerVillageBuildingSpriteAlphaKeyConfig.MaxGraySaturation;
    int fade = NewcomerVillageBuildingSpriteAlphaKeyConfig.EdgeFadeRange;
    int key = NewcomerVillageBuildingSpriteAlphaKeyConfig.BackgroundMinChannel;
    bool isBright = minRgb >= key - fade;
    return isGray && isBright;
  }

  private static byte ComputeAlpha(int minRgb)
  {
    int key = NewcomerVillageBuildingSpriteAlphaKeyConfig.BackgroundMinChannel;
    int fade = NewcomerVillageBuildingSpriteAlphaKeyConfig.EdgeFadeRange;
    int start = key - fade;
    if (minRgb >= key)
      return 0;
    if (minRgb <= start)
      return 255;
    float t = (minRgb - start) / (float)fade;
    return (byte)Math.Clamp(255 * (1f - t), 0, 255);
  }

  private static int MaxChannel(Color c) => Math.Max(c.R, Math.Max(c.G, c.B));
}
