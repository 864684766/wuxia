namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 单名 NPC 呼吸/待机动画参数（时间轴由 <see cref="SceneCharacterNpcBreathTimelineCatalog"/> 生成）。
/// </summary>
/// <param name="FrameCount">横向帧数（至少 1）。</param>
/// <param name="TransitionMode">切换方式；默认见 <see cref="SceneCharacterNpcAnimationDefaults"/>。</param>
/// <param name="HoldInterpStepSeconds">插帧 Hold 每步秒数。</param>
/// <param name="InterpHoldsPerKeyframe">插帧 Hold 每关键帧重复次数。</param>
/// <param name="HoldEndSeconds">硬切/叠化端点停留秒数。</param>
/// <param name="HoldMidSeconds">硬切/叠化中间帧停留秒数。</param>
/// <param name="CrossfadeTransitionSeconds">叠化过渡步秒数。</param>
/// <param name="CustomInterpHoldFrameSequence">
/// 自定义插帧序列（如含美术中间帧的 <c>0,0,1,1,…</c>）；为 null 时自动生成往返序列。
/// </param>
public readonly record struct SceneCharacterNpcAnimationSpec(
  int FrameCount,
  SceneCharacterBreathTransitionMode TransitionMode =
    SceneCharacterNpcAnimationDefaults.TransitionMode,
  float HoldInterpStepSeconds = SceneCharacterNpcAnimationDefaults.HoldInterpStepSeconds,
  int InterpHoldsPerKeyframe = SceneCharacterNpcAnimationDefaults.InterpHoldsPerKeyframe,
  float HoldEndSeconds = SceneCharacterNpcAnimationDefaults.HoldEndSeconds,
  float HoldMidSeconds = SceneCharacterNpcAnimationDefaults.HoldMidSeconds,
  float CrossfadeTransitionSeconds = SceneCharacterNpcAnimationDefaults.CrossfadeTransitionSeconds,
  int[]? CustomInterpHoldFrameSequence = null);
