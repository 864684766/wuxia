namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 主角面朝方向。
/// </summary>
public enum PlayerFacing
{
  /// <summary>朝下。</summary>
  Down = 0,

  /// <summary>朝上。</summary>
  Up = 1,

  /// <summary>朝右。</summary>
  Right = 2,

  /// <summary>朝左（绘制时翻转右向帧）。</summary>
  Left = 3,
}
