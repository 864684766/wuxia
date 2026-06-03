namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 区块 S114/S115 中央住宅摆放参数（南侧草地，入口贴近村道）。
/// </summary>
public static class NewcomerVillageBuildingSector114PlacementConfig
{
  /// <summary>由 S055 迁入的中央住宅精灵编号（buildSprites #8）。</summary>
  public const int RelocatedHouseSpriteId = 8;

  /// <summary>中央住宅底部中心世界 X（靠右，避开西侧村道）。</summary>
  public const float RelocatedHouseBottomCenterX = 610f;

  /// <summary>中央住宅基准底部中心 Y（S114 初址）。</summary>
  public const float RelocatedHouseBaseBottomCenterY = 990f;

  /// <summary>向下微调像素（靠近 S114/S115 村道）。</summary>
  public const float RelocatedHouseDownwardOffsetPixels = 60f;

  /// <summary>中央住宅底部中心世界 Y。</summary>
  public const float RelocatedHouseBottomCenterY =
    RelocatedHouseBaseBottomCenterY + RelocatedHouseDownwardOffsetPixels;
}
