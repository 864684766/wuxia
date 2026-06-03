using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 强制建筑精灵可见像素为完全不透明，避免半透明描边叠色发白。
/// </summary>
public static class BuildingSpriteOpaqueBodyEnforcer
{
  /// <summary>
  /// 将仍可见的像素设为 Alpha=255。
  /// </summary>
  /// <param name="pixels">像素数组。</param>
  public static void Enforce(Color[] pixels)
  {
    byte minAlpha = NewcomerVillageBuildingSpriteAlphaKeyConfig.OpaqueBodyMinAlpha;
    for (int i = 0; i < pixels.Length; i++)
      pixels[i] = EnforceOne(pixels[i], minAlpha);
  }

  private static Color EnforceOne(Color color, byte minAlpha)
  {
    if (color.A < minAlpha)
      return Color.Transparent;
    return new Color(color.R, color.G, color.B, (byte)255);
  }
}
