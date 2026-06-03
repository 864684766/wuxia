namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 单名场景人物动画已播放时长（秒）。
/// </summary>
public struct SceneCharacterAnimElapsedState
{
  /// <summary>累计动画时间（秒）。</summary>
  public float ElapsedSeconds;

  /// <summary>
  /// 推进动画时钟。
  /// </summary>
  /// <param name="deltaSeconds">帧间隔秒数。</param>
  public void Advance(float deltaSeconds)
  {
    ElapsedSeconds += deltaSeconds;
  }
}
