using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫缩放（与主角相同：按当前帧源矩形高度 → 44 逻辑像素）。
/// </summary>
public static class NewcomerVillageFarmerWorldScaleFromTrimProvider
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
      NewcomerVillageFarmerSpriteTrimReferenceHeightConfig.ReferenceTrimHeightPixels,
      NewcomerVillageCharacterDisplayConfig.LogicalDisplayHeightPixels);
  }
}
