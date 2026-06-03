using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫呼吸：硬切帧（无叠化）+ 仅 Hold 步。
/// </summary>
public static class NewcomerVillageFarmerBreathAnimationConfig
{
  /// <summary>帧切换方式（像素风默认硬切）。</summary>
  public const SceneCharacterBreathTransitionMode TransitionMode =
    SceneCharacterBreathTransitionMode.HardCut;

  /// <summary>端点帧停留（秒）。</summary>
  public const float HoldEndSeconds = 1.4f;

  /// <summary>中间帧停留（秒，略长避免切帧闪没）。</summary>
  public const float HoldMidSeconds = 0.9f;

  /// <summary>硬切时间轴（0→1→2→1→0，每步仅 Hold）。</summary>
  public static readonly SceneCharacterBreathTimelineStep[] HardCutTimelineSteps =
  {
    SceneCharacterBreathTimelineStepFactory.Hold(0, HoldEndSeconds),
    SceneCharacterBreathTimelineStepFactory.Hold(1, HoldMidSeconds),
    SceneCharacterBreathTimelineStepFactory.Hold(2, HoldEndSeconds),
    SceneCharacterBreathTimelineStepFactory.Hold(1, HoldMidSeconds),
    SceneCharacterBreathTimelineStepFactory.Hold(0, HoldEndSeconds),
  };

  /// <summary>叠化时间轴（备选，不推荐）。</summary>
  public static readonly SceneCharacterBreathTimelineStep[] CrossfadeTimelineSteps =
  {
    SceneCharacterBreathTimelineStepFactory.Hold(0, HoldEndSeconds),
    SceneCharacterBreathTimelineStepFactory.Transition(0, 1, 0.26f),
    SceneCharacterBreathTimelineStepFactory.Hold(1, HoldMidSeconds),
    SceneCharacterBreathTimelineStepFactory.Transition(1, 2, 0.26f),
    SceneCharacterBreathTimelineStepFactory.Hold(2, HoldEndSeconds),
    SceneCharacterBreathTimelineStepFactory.Transition(2, 1, 0.26f),
    SceneCharacterBreathTimelineStepFactory.Hold(1, HoldMidSeconds),
    SceneCharacterBreathTimelineStepFactory.Transition(1, 0, 0.26f),
  };

  /// <summary>
  /// 当前启用的时间轴。
  /// </summary>
  /// <returns>步骤表。</returns>
  public static SceneCharacterBreathTimelineStep[] GetActiveTimelineSteps()
  {
    if (TransitionMode == SceneCharacterBreathTransitionMode.Crossfade)
      return CrossfadeTimelineSteps;
    return HardCutTimelineSteps;
  }
}
