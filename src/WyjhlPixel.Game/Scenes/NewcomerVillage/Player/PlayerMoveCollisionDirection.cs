namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 移动碰撞采样所用的行进方向（与分轴位移一致）。
/// </summary>
public enum PlayerMoveCollisionDirection
{
  /// <summary>无位移（站立检测用均衡采样）。</summary>
  None = 0,

  /// <summary>向上（世界 Y 减小）。</summary>
  Up = 1,

  /// <summary>向下（世界 Y 增大）。</summary>
  Down = 2,

  /// <summary>向左（世界 X 减小）。</summary>
  Left = 3,

  /// <summary>向右（世界 X 增大）。</summary>
  Right = 4,
}
