using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农妇缩放（与主角、农夫相同：44 逻辑像素高）。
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
    _ = frameIndex;
    return SceneCharacterIntegerLogicalHeightScaleResolver.Resolve(
      NewcomerVillageWomanFarmerSpriteTrimReferenceHeightConfig.ReferenceTrimHeightPixels,
      NewcomerVillageCharacterDisplayConfig.LogicalDisplayHeightPixels);
  }
}
