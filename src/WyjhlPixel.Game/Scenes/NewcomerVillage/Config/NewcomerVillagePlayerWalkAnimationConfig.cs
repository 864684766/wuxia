namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 主角行走动画节奏（乒乓列，避免硬切 idle）。
/// </summary>
public static class NewcomerVillagePlayerWalkAnimationConfig
{
  /// <summary>走完 0→1→2→1 四步的周期（秒）。</summary>
  public const float CycleSeconds = 0.52f;

  /// <summary>行走帧列序列（不含站立列）。</summary>
  public static readonly int[] WalkColumns = { 0, 1, 2, 1 };
}
