namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 创建标准 NPC 待机动画规格（默认插帧 Hold）。
/// </summary>
public static class SceneCharacterNpcAnimationSpecFactory
{
  /// <summary>
  /// 标准呼吸往返：自动生成 <c>0,0,1,1,…,n,n,…,1,1,0,0</c> 插帧 Hold 时间轴。
  /// </summary>
  /// <param name="frameCount">精灵表横向帧数。</param>
  /// <returns>动画规格。</returns>
  public static SceneCharacterNpcAnimationSpec CreateStandardBreath(int frameCount)
  {
    return new SceneCharacterNpcAnimationSpec(
      System.Math.Max(1, frameCount));
  }

  /// <summary>
  /// 使用项目默认参数的标准呼吸（可覆盖切换方式与步长）。
  /// </summary>
  /// <param name="frameCount">帧数。</param>
  /// <param name="transitionMode">切换方式。</param>
  /// <param name="holdInterpStepSeconds">插帧 Hold 步长；null 用默认。</param>
  /// <returns>动画规格。</returns>
  public static SceneCharacterNpcAnimationSpec CreateStandardBreath(
    int frameCount,
    SceneCharacterBreathTransitionMode transitionMode,
    float? holdInterpStepSeconds = null)
  {
    return new SceneCharacterNpcAnimationSpec(
      System.Math.Max(1, frameCount),
      transitionMode,
      holdInterpStepSeconds ?? SceneCharacterNpcAnimationDefaults.HoldInterpStepSeconds);
  }

  /// <summary>
  /// 精灵表已含手绘中间帧时，按显式帧序列播放（仍为硬切插帧 Hold）。
  /// </summary>
  /// <param name="frameSequence">每步帧索引，如 <c>0,0,1,1,2,2,1,1,0,0</c> 或含中间帧索引。</param>
  /// <param name="holdInterpStepSeconds">每步秒数。</param>
  /// <returns>动画规格。</returns>
  public static SceneCharacterNpcAnimationSpec CreateInterpHoldSequence(
    int[] frameSequence,
    float holdInterpStepSeconds = SceneCharacterNpcAnimationDefaults.HoldInterpStepSeconds)
  {
    int max = 0;
    for (int i = 0; i < frameSequence.Length; i++)
      max = System.Math.Max(max, frameSequence[i]);
    return new SceneCharacterNpcAnimationSpec(
      max + 1,
      SceneCharacterBreathTransitionMode.InterpHold,
      holdInterpStepSeconds,
      CustomInterpHoldFrameSequence: frameSequence);
  }
}
