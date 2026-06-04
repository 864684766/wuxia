namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 呼吸帧切换方式（像素风推荐 HardCut）。
/// </summary>
public enum SceneCharacterBreathTransitionMode
{
  /// <summary>硬切：仅停留步，无 Alpha 叠化（星露谷/RM 常用）。</summary>
  HardCut = 0,

  /// <summary>叠化：相邻帧 Alpha 混合（易重影，仅作备选）。</summary>
  Crossfade = 1,

  /// <summary>插帧 Hold：关键帧各多停一步（硬切，无叠化；星露谷/RM 常用）。</summary>
  InterpHold = 2,
}
