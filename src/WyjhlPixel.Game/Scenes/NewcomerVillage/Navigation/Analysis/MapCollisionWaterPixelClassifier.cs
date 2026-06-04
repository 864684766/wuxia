using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 识别碰撞图中的蓝色水域标记（与 generate_water_flow_frames.py 规则一致）。
/// </summary>
public static class MapCollisionWaterPixelClassifier
{
  /// <summary>
  /// 像素是否为水域标记。
  /// </summary>
  /// <param name="pixel">碰撞图像素。</param>
  /// <returns>是否水域。</returns>
  public static bool IsWater(Color pixel)
  {
    return pixel.B >= 150 && pixel.R <= 120 && pixel.G <= 150;
  }
}
