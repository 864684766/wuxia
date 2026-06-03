namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 区块 S027 大宅摆放参数（北侧左上聚落）。
/// </summary>
public static class NewcomerVillageBuildingSector027PlacementConfig
{
  /// <summary>大宅精灵编号（buildSprites #0）。</summary>
  public const int LargeHouseSpriteId = 0;

  /// <summary>大宅底部中心世界 X。</summary>
  public const float LargeHouseBottomCenterX = 270f;

  /// <summary>相对先前位置的向下微调像素（避开上方边界）。</summary>
  public const float LargeHouseDownwardOffsetPixels = 10f;

  /// <summary>大宅底部中心世界 Y（基准 315 + 向下偏移）。</summary>
  public const float LargeHouseBottomCenterY = 315f + LargeHouseDownwardOffsetPixels;

  /// <summary>大宅正前方深度排序容差（底边上方仍视为主角在前）。</summary>
  public const float LargeHouseDepthSortFrontTolerancePixels = 18f;
}
