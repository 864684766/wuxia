using System;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// UserRole 单像素近白底判定（本体强制不透明）。
/// </summary>
public static class UserRoleAlphaKeyEvaluator
{
  /// <summary>
  /// 对单像素去除近白底，保留角色本体不透明。
  /// </summary>
  /// <param name="color">原始颜色。</param>
  /// <returns>处理后的颜色。</returns>
  public static Color Evaluate(Color color)
  {
    if (IsBackground(color))
      return Color.Transparent;
    return new Color(color.R, color.G, color.B, (byte)255);
  }

  private static bool IsBackground(Color color)
  {
    int minRgb = Math.Min(color.R, Math.Min(color.G, color.B));
    int spread = MaxChannel(color) - minRgb;
    return spread <= UserRoleSpriteAlphaKeyConfig.MaxBackgroundSaturation
      && minRgb >= UserRoleSpriteAlphaKeyConfig.BackgroundMinChannel;
  }

  private static int MaxChannel(Color color)
    => Math.Max(color.R, Math.Max(color.G, color.B));
}
