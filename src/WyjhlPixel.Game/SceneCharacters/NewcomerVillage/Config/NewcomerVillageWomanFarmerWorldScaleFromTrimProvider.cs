using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农妇缩放（210×140 原图 1:1 像素绘制，不二次缩放）。
/// </summary>
public static class NewcomerVillageWomanFarmerWorldScaleFromTrimProvider
{
  /// <summary>与 PNG 像素 1:1。</summary>
  public const float NativeAssetWorldScale = 1f;

  /// <summary>
  /// 按帧索引计算世界缩放。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <returns>scale。</returns>
  public static float Get(int frameIndex)
  {
    _ = frameIndex;
    return NativeAssetWorldScale;
  }
}
