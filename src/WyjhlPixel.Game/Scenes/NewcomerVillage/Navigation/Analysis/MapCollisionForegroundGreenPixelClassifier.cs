using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 识别碰撞图中的绿色前景遮挡标记。
/// </summary>
public static class MapCollisionForegroundGreenPixelClassifier
{
  /// <summary>
  /// 像素是否是绿色前景标记。
  /// </summary>
  /// <param name="pixel">碰撞图像素。</param>
  /// <returns>是否绿色前景。</returns>
  public static bool IsForegroundGreen(Color pixel)
  {
    return pixel.G >= 120 && pixel.R <= 90
      && pixel.B <= 130 && pixel.G > pixel.R + 40;
  }
}
