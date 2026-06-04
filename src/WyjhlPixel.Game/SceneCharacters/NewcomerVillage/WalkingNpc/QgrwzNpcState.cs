using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 乞丐老人运行时状态。
/// </summary>
public sealed class QgrwzNpcState
{
  /// <summary>世界脚底（移动与碰撞）。</summary>
  public Vector2 Position { get; set; }

  /// <summary>绘制用吸附脚底。</summary>
  public Vector2 DisplayPosition { get; set; }

  /// <summary>面朝方向。</summary>
  public QgrwzNpcFacing Facing { get; set; }

  /// <summary>是否正在行走。</summary>
  public bool IsMoving { get; set; }

  /// <summary>闲逛方向（单位向量）。</summary>
  public Vector2 WanderDirection { get; set; }

  /// <summary>行走动画列。</summary>
  public int AnimColumn { get; set; }

  /// <summary>行走动画计时。</summary>
  public float AnimTimer { get; set; }

  /// <summary>换向冷却剩余秒数。</summary>
  public float TurnCooldownSeconds { get; set; }

  /// <summary>闲逛节奏：当前是否为行走段（否则为停顿段）。</summary>
  public bool IsWanderWalking { get; set; }

  /// <summary>当前行走/停顿段剩余秒数。</summary>
  public float WanderPhaseSecondsRemaining { get; set; }

  /// <summary>对话中暂停移动。</summary>
  public bool IsPausedForDialogue { get; set; }
}
