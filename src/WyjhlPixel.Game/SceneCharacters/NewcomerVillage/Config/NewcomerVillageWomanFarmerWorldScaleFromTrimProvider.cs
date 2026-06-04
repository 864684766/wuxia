using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农妇缩放（按当前帧裁剪高度，与主角同高）。
/// </summary>
public static class NewcomerVillageWomanFarmerWorldScaleFromTrimProvider
{
  /// <summary>
  /// 按帧索引计算世界缩放。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <returns>scale。</returns>
  public static float Get(int frameIndex)
  {
    var trim = NewcomerVillageWomanFarmerSpriteTrimFrameRects.Get(frameIndex);
    return NewcomerVillageCharacterWorldScaleProvider.FromSourceHeight(trim.Height);
  }
}
