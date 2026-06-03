namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 呼吸时间轴阶段类型（成熟 2D 常用：停留 + 定长过渡）。
/// </summary>
public enum SceneCharacterBreathTimelinePhaseKind
{
  /// <summary>单帧停留，无叠化。</summary>
  Hold = 0,

  /// <summary>两帧定长叠化过渡。</summary>
  Transition = 1,
}
