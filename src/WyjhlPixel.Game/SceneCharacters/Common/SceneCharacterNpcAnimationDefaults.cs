namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 全项目 NPC 待机动画默认参数（插帧 Hold 为标配）。
/// </summary>
public static class SceneCharacterNpcAnimationDefaults
{
  /// <summary>默认切换方式：插帧 Hold（硬切、无叠化）。</summary>
  public const SceneCharacterBreathTransitionMode TransitionMode =
    SceneCharacterBreathTransitionMode.InterpHold;

  /// <summary>插帧 Hold 每步停留（秒）。</summary>
  public const float HoldInterpStepSeconds = 0.55f;

  /// <summary>每个关键帧重复停留次数（模拟手绘中间帧）。</summary>
  public const int InterpHoldsPerKeyframe = 2;

  /// <summary>硬切端点帧停留（秒）。</summary>
  public const float HoldEndSeconds = 1.4f;

  /// <summary>硬切中间帧停留（秒）。</summary>
  public const float HoldMidSeconds = 0.9f;

  /// <summary>叠化过渡步时长（秒，仅 Crossfade 模式）。</summary>
  public const float CrossfadeTransitionSeconds = 0.26f;
}
