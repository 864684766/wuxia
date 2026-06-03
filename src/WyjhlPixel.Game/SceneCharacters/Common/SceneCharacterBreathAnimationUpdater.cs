namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 批量推进场景人物呼吸动画时钟。
/// </summary>
public static class SceneCharacterBreathAnimationUpdater
{
  /// <summary>
  /// 更新全部人物动画状态。
  /// </summary>
  /// <param name="states">动画状态数组。</param>
  /// <param name="deltaSeconds">帧间隔秒数。</param>
  public static void Update(SceneCharacterAnimElapsedState[] states, float deltaSeconds)
  {
    for (int i = 0; i < states.Length; i++)
      states[i].Advance(deltaSeconds);
  }
}
