namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 碰撞底图采样参数：黑/暗=阻挡，亮=可走。
/// </summary>
public static class MapCollisionMaskConfig
{
  /// <summary>
  /// 像素平均亮度不低于此值视为可走（0–255）。
  /// </summary>
  public const int WalkableLuminanceMin = 128;

  /// <summary>调试 overlay / 格子分析用障碍膨胀（碰撞图像素）。</summary>
  public const int ObstacleInflatePixels = 1;

  /// <summary>主角脚底采样用安全边距（碰撞图像素，远离水/崖）。</summary>
  public const int PlayerSafetyObstacleInflatePixels = 2;

  /// <summary>窄道/桥梁前探点用膨胀（0=避免空气墙）。</summary>
  public const int NarrowPathLeadObstacleInflatePixels = 0;

  /// <summary>窄道脚底线用膨胀（略小于安全值，兼顾过桥）。</summary>
  public const int NarrowPathFootObstacleInflatePixels = 1;

  /// <summary>可走跨度低于此值（世界像素）视为窄道。</summary>
  public const float NarrowCorridorMaxSpanPixels = 32f;

  /// <summary>窄道宽度扫描最大半径（世界像素）。</summary>
  public const int NarrowCorridorScanMaxPixels = 48;
}
