using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫世界缩放（三帧共用同一值，frameIndex 仅保留兼容签名）。
/// </summary>
public static class NewcomerVillageFarmerWorldScalePerFrameProvider
{
  /// <summary>
  /// 获取世界缩放（各帧相同）。
  /// </summary>
  /// <param name="frameIndex">帧索引（未参与计算）。</param>
  /// <returns>scale。</returns>
  public static float Get(int frameIndex)
  {
    return NewcomerVillageFarmerWorldScaleFromTrimProvider.Get(frameIndex);
  }
}
