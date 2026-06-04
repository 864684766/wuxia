namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 场景人物呼吸类待机动画遗留常量；新 NPC 请用 <see cref="SceneCharacterNpcAnimationDefaults"/>。
/// </summary>
public static class SceneCharacterBreathAnimationConfig
{
  /// <summary>默认呼吸帧数（仅作参考；各角色以自身精灵表为准）。</summary>
  public const int FrameCount = 3;

  /// <summary>默认插帧 Hold 步长（秒），与 <see cref="SceneCharacterNpcAnimationDefaults"/> 一致。</summary>
  public const float FrameSeconds = SceneCharacterNpcAnimationDefaults.HoldInterpStepSeconds;
}
