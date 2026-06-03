namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 主角圆形碰撞体与物理移动参数。
/// </summary>
public static class NewcomerVillagePlayerPhysicsConfig
{
  /// <summary>圆形碰撞半径（世界像素，窄道宜偏小）。</summary>
  public const float CircleRadius = 6f;

  /// <summary>圆心相对底边中心的 Y 偏移（向上为负，与半径一致）。</summary>
  public const float CircleCenterOffsetY = -6f;

  /// <summary>合并位移后 MTV 推回最大迭代次数。</summary>
  public const int MaxPushIterations = 10;

  /// <summary>是否启用分离轴滑墙（Wall Sliding）。</summary>
  public const bool EnableWallSliding = true;

  /// <summary>滑墙时同时尝试 XY 与 YX 顺序并取更优结果。</summary>
  public const bool UseDualOrderWallSlide = true;

  /// <summary>网格兜底仅检测圆心（减轻脚底空气墙）。</summary>
  public const bool GridBackstopCenterOnly = true;

  /// <summary>网格阻挡时尝试保留单轴位移。</summary>
  public const bool GridBackstopKeepPartialSlide = true;

  /// <summary>从碰撞图提取边界线段的格子边长（世界像素）。</summary>
  public const int SegmentExtractionCellSize = 4;

  /// <summary>线段空间索引桶边长（世界像素）。</summary>
  public const int SegmentSpatialCellSize = 128;

  /// <summary>
  /// 碰撞底图垂直校准（世界像素）：正值=碰撞层屏幕上移；负值=下移。
  /// </summary>
  public const float CollisionMaskOffsetY = 5f;
}
