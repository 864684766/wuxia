using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫待机动画规格（委托通用 NPC 插帧 Hold 管线）。
/// </summary>
public static class NewcomerVillageFarmerBreathAnimationConfig
{
  /// <summary>
  /// 农夫呼吸动画（标准往返插帧 Hold，与全项目 NPC 默认一致）。
  /// </summary>
  public static SceneCharacterNpcAnimationSpec Spec =>
    SceneCharacterNpcAnimationSpecFactory.CreateStandardBreath(
      NewcomerVillageFarmerSpriteConfig.BreathFrameCount);
}
