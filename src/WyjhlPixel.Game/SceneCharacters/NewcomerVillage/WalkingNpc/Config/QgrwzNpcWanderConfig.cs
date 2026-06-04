namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

/// <summary>
/// 乞丐老人闲逛参数。
/// </summary>
public static class QgrwzNpcWanderConfig
{
  /// <summary>行走速度（世界像素/秒）。</summary>
  public const float MoveSpeed = 22f;

  /// <summary>连续行走时长（秒）。</summary>
  public const float WalkDurationSeconds = 1.35f;

  /// <summary>站立停顿时长（秒）。</summary>
  public const float PauseDurationSeconds = 2f;

  /// <summary>出生后的首次停顿（秒）。</summary>
  public const float InitialPauseSeconds = 0.8f;

  /// <summary>碰墙后换向冷却（秒），避免每帧乱转。</summary>
  public const float TurnCooldownSeconds = 0.15f;
}
