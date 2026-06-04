using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Input;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Dialogue;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Placement;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 乞丐老人：闲逛、碰撞换向、对话停走。
/// </summary>
public sealed class QgrwzNpcController
{
  private readonly QgrwzNpcState _state = new();
  private readonly QgrwzNpcDialogueController _dialogue = new();

  /// <summary>运行时状态。</summary>
  public QgrwzNpcState State => _state;

  /// <summary>对话控制器。</summary>
  public QgrwzNpcDialogueController Dialogue => _dialogue;

  /// <summary>是否对话中（主角亦应暂停）。</summary>
  public bool IsDialogueActive => _dialogue.IsActive;

  /// <summary>初始化出生点与闲逛方向。</summary>
  public void Reset()
  {
    _state.Position = QgrwzNpcWorldPositionBuilder.Build();
    _state.WanderDirection = QgrwzNpcWanderDirectionPicker.Pick(Vector2.Zero);
    _state.Facing = QgrwzNpcFacingFromDirectionResolver.Resolve(_state.WanderDirection);
    _state.IsMoving = false;
    _state.IsPausedForDialogue = false;
    _state.IsWanderWalking = false;
    _state.WanderPhaseSecondsRemaining = QgrwzNpcWanderConfig.InitialPauseSeconds;
    _dialogue.Session.End();
  }

  /// <summary>
  /// 更新移动、动画与对话。
  /// </summary>
  public void Update(
    GameTime gameTime,
    MapPhysicsCollisionWorld physics,
    Vector2 playerFeet,
    InputState input,
    float cameraZoom)
  {
    float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
    _dialogue.Update(input, _state, playerFeet);
    if (_dialogue.IsActive)
    {
      _state.IsMoving = false;
      _state.Facing = QgrwzNpcFacingFromDirectionResolver.ResolveToward(
        _state.Position, playerFeet);
    }
    else
    {
      ApplyWander(dt, physics, playerFeet);
    }
    QgrwzNpcAnimator.Update(_state, dt);
    QgrwzNpcDisplayPositionUpdater.Update(_state, cameraZoom);
  }

  private void ApplyWander(
    float deltaSeconds,
    MapPhysicsCollisionWorld physics,
    Vector2 playerFeet)
  {
    AdvanceWanderCadence(deltaSeconds);
    if (!_state.IsWanderWalking)
    {
      _state.IsMoving = false;
      return;
    }
    if (_state.TurnCooldownSeconds > 0f)
      _state.TurnCooldownSeconds -= deltaSeconds;
    var dir = _state.WanderDirection;
    if (dir == Vector2.Zero)
      dir = QgrwzNpcWanderDirectionPicker.Pick(Vector2.Zero);
    _state.IsMoving = true;
    var delta = dir * QgrwzNpcWanderConfig.MoveSpeed * deltaSeconds;
    bool blocked = QgrwzNpcMovementApplier.TryMove(_state, delta, physics, playerFeet);
    if (blocked && _state.TurnCooldownSeconds <= 0f)
    {
      _state.WanderDirection = QgrwzNpcWanderDirectionPicker.Pick(dir);
      _state.TurnCooldownSeconds = QgrwzNpcWanderConfig.TurnCooldownSeconds;
    }
    _state.Facing = QgrwzNpcFacingFromDirectionResolver.Resolve(_state.WanderDirection);
  }

  private void AdvanceWanderCadence(float deltaSeconds)
  {
    _state.WanderPhaseSecondsRemaining -= deltaSeconds;
    if (_state.WanderPhaseSecondsRemaining > 0f)
      return;
    if (_state.IsWanderWalking)
    {
      _state.IsWanderWalking = false;
      _state.WanderPhaseSecondsRemaining = QgrwzNpcWanderConfig.PauseDurationSeconds;
      return;
    }
    _state.IsWanderWalking = true;
    _state.WanderDirection = QgrwzNpcWanderDirectionPicker.Pick(_state.WanderDirection);
    _state.WanderPhaseSecondsRemaining = QgrwzNpcWanderConfig.WalkDurationSeconds;
  }
}
