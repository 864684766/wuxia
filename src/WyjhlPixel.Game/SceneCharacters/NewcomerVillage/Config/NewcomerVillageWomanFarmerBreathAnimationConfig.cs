using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农妇待机动画规格（通用 NPC 插帧 Hold）。
/// </summary>
public static class NewcomerVillageWomanFarmerBreathAnimationConfig
{
  /// <summary>农妇呼吸动画规格。</summary>
  public static SceneCharacterNpcAnimationSpec Spec =>
    SceneCharacterNpcAnimationSpecFactory.CreateStandardBreath(
      NewcomerVillageWomanFarmerSpriteConfig.BreathFrameCount);
}
