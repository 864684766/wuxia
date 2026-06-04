using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 判断碰撞底图单个像素是否可走（白/亮）。
/// </summary>
public static class MapCollisionPixelWalkableChecker
{
  /// <summary>
  /// 采样像素是否可走。
  /// </summary>
  /// <param name="pixel">纹理像素。</param>
  /// <returns>亮度达阈值则为可走。</returns>
  public static bool IsWalkable(Color pixel)
  {
    if (MapCollisionWaterPixelClassifier.IsWater(pixel))
      return false;
    if (MapCollisionForegroundGreenPixelClassifier.IsForegroundGreen(pixel))
      return true;
    int luminance = (pixel.R + pixel.G + pixel.B) / 3;
    return luminance >= MapCollisionMaskConfig.WalkableLuminanceMin;
  }
}
