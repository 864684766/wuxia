using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Core.Input;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 驱动主角移动、动画与相机跟随（圆形矢量碰撞）。
/// </summary>
public sealed class NewcomerVillagePlayerController
{
  private readonly Camera2D _camera;
  private readonly InputState _input;
  private readonly NewcomerVillagePlayerState _state;
  private readonly MapPhysicsCollisionWorld _physics;

  /// <summary>主角状态。</summary>
  public NewcomerVillagePlayerState State => _state;

  /// <summary>是否允许玩家移动（对话时关闭）。</summary>
  public bool MovementEnabled { get; set; } = true;

  /// <summary>行走 NPC 脚底阻挡（由场景每帧注入）。</summary>
  public Vector2? WalkingNpcBlockFeet { get; set; }

  /// <summary>
  /// 创建主角控制器。
  /// </summary>
  /// <param name="camera">场景相机。</param>
  /// <param name="input">输入状态。</param>
  /// <param name="physics">物理碰撞世界。</param>
  public NewcomerVillagePlayerController(
    Camera2D camera,
    InputState input,
    MapPhysicsCollisionWorld physics)
  {
    _camera = camera;
    _input = input;
    _physics = physics;
    _state = new NewcomerVillagePlayerState(NewcomerVillagePlayerConfig.SpawnPosition);
  }

  /// <summary>更新主角与相机。</summary>
  /// <param name="gameTime">帧计时。</param>
  public void Update(GameTime gameTime)
  {
    float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
    ApplyMovement(dt);
    NewcomerVillagePlayerAnimator.Update(_state, dt);
    RefreshDisplayPosition();
    FollowCamera();
  }

  private void RefreshDisplayPosition()
  {
    NewcomerVillagePlayerDisplayPositionUpdater.Update(
      _state, _camera.Zoom);
  }

  private void ApplyMovement(float deltaSeconds)
  {
    if (!MovementEnabled)
      return;
    var dir = NewcomerVillagePlayerInputReader.ReadMoveDirection(_input);
    _state.IsMoving = dir != Vector2.Zero;
    if (!_state.IsMoving)
      return;
    UpdateFacing(dir);
    var delta = dir * NewcomerVillagePlayerConfig.MoveSpeed * deltaSeconds;
    NewcomerVillagePlayerMovementApplier.Apply(
      _state, _physics, delta, WalkingNpcBlockFeet);
  }

  private void UpdateFacing(Vector2 dir)
  {
    if (System.MathF.Abs(dir.X) > System.MathF.Abs(dir.Y))
    {
      _state.Facing = dir.X > 0f ? PlayerFacing.Right : PlayerFacing.Left;
      return;
    }
    _state.Facing = dir.Y > 0f ? PlayerFacing.Down : PlayerFacing.Up;
  }

  private void FollowCamera()
  {
    _camera.Follow(_state.DisplayPosition);
  }
}
