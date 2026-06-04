namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

/// <summary>
/// 乞丐老人圆形碰撞（与主角同规格）。
/// </summary>
public static class QgrwzNpcPhysicsConfig
{
  /// <summary>碰撞半径（世界像素）。</summary>
  public const float CircleRadius = 6f;

  /// <summary>圆心相对脚底 Y 偏移。</summary>
  public const float CircleCenterOffsetY = -6f;

  /// <summary>移动受阻判定：实际位移低于期望的比例阈值。</summary>
  public const float BlockedMoveRatioThreshold = 0.2f;
}
