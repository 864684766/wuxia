using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫三帧共用世界缩放（单一常量，不按帧变化）。
/// </summary>
public static class NewcomerVillageFarmerWorldScaleConstantResolver
{
  /// <summary>
  /// 解析共用世界缩放。
  /// </summary>
  /// <returns>SpriteBatch 缩放。</returns>
  public static float Resolve()
  {
    return SceneCharacterIntegerLogicalHeightScaleResolver.Resolve(
      NewcomerVillageFarmerSpriteUniformScaleConfig.ScaleSourceHeightPixels,
      NewcomerVillageCharacterDisplayConfig.LogicalDisplayHeightPixels);
  }
}
