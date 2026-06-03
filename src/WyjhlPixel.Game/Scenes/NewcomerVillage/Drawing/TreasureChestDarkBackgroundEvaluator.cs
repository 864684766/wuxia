using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 判断宝箱素材黑色背景是否应透明。
/// </summary>
public static class TreasureChestDarkBackgroundEvaluator
{
  /// <summary>
  /// 像素是否为黑色背景。
  /// </summary>
  /// <param name="color">原始像素。</param>
  /// <returns>是否背景。</returns>
  public static bool IsBackground(Color color)
  {
    return color.R <= 8 && color.G <= 8 && color.B <= 8;
  }
}
