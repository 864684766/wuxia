using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Animation;

/// <summary>
/// 推进新手村场景人物动画时钟。
/// </summary>
public static class NewcomerVillageSceneCharacterAnimUpdater
{
  /// <summary>
  /// 更新全部人物动画。
  /// </summary>
  /// <param name="buffer">动画缓冲。</param>
  /// <param name="deltaSeconds">帧间隔秒数。</param>
  public static void Update(
    NewcomerVillageSceneCharacterAnimStateBuffer buffer,
    float deltaSeconds)
  {
    SceneCharacterBreathAnimationUpdater.Update(buffer.GetStates(), deltaSeconds);
  }
}
