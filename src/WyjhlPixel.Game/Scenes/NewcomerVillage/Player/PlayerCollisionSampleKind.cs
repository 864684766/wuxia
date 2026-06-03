namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 主角碰撞采样点类别（决定障碍膨胀半径）。
/// </summary>
public enum PlayerCollisionSampleKind
{
  /// <summary>脚底横向线（左/中/右），使用安全边距。</summary>
  FootLine = 0,

  /// <summary>行进方向前探点，窄道时可放宽。</summary>
  DirectionLead = 1,
}
