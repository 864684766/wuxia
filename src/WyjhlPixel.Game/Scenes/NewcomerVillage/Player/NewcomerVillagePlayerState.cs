using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 主角运行时状态（位置、朝向、动画）。
/// </summary>
public sealed class NewcomerVillagePlayerState
{
  /// <summary>物理世界坐标底边中心（移动与碰撞）。</summary>
  public Vector2 Position { get; set; }

  /// <summary>绘制与相机跟随用的吸附脚底坐标。</summary>
  public Vector2 DisplayPosition { get; set; }

  /// <summary>面朝方向。</summary>
  public PlayerFacing Facing { get; set; }

  /// <summary>是否正在移动。</summary>
  public bool IsMoving { get; set; }

  /// <summary>行走动画列索引（0–2）。</summary>
  public int AnimColumn { get; set; }

  /// <summary>行走动画计时（秒）。</summary>
  public float AnimTimer { get; set; }

  /// <summary>
  /// 创建主角状态。
  /// </summary>
  /// <param name="spawnPosition">出生点。</param>
  public NewcomerVillagePlayerState(Vector2 spawnPosition)
  {
    Position = spawnPosition;
    DisplayPosition = PlayerDisplayPositionSnapper.Snap(
      spawnPosition,
      Config.NewcomerVillageMapConfig.DefaultZoom);
    Facing = PlayerFacing.Down;
    AnimColumn = Config.UserRoleSpriteConfig.IdleColumnIndex;
  }
}
