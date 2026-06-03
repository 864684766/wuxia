using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 构建单层阴影着色（基色 × 层 Alpha）。
/// </summary>
public static class BuildingShadowSpriteLayerColorBuilder
{
  /// <summary>
  /// 由脚底与层参数生成颜色。
  /// </summary>
  /// <param name="footCenter">建筑脚底。</param>
  /// <param name="layer">层参数。</param>
  /// <returns>乘色。</returns>
  public static Color Build(
    Vector2 footCenter,
    BuildingShadowPaintLayerEntry layer)
  {
    var baseColor = BuildingShadowLightColorBuilder.Build(footCenter);
    byte a = ScaleAlpha(baseColor.A, layer.AlphaMultiplier);
    return new Color(baseColor.R, baseColor.G, baseColor.B, a);
  }

  private static byte ScaleAlpha(byte baseAlpha, float multiplier)
  {
    int scaled = (int)(baseAlpha * multiplier);
    return (byte)System.Math.Clamp(scaled, 0, 255);
  }
}
