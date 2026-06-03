namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 区块 S097/S098 交界建筑摆放参数（偏左下方草地）。
/// </summary>
public static class NewcomerVillageBuildingSector097098PlacementConfig
{
  /// <summary>由 S051 迁入的侧翼民居精灵编号（buildSprites #7）。</summary>
  public const int RelocatedSmallHouseSpriteId = 7;

  /// <summary>侧翼民居底部中心世界 X（近 S097/S098 分界，略偏 S097）。</summary>
  public const float RelocatedSmallHouseBottomCenterX = 102f;

  /// <summary>侧翼民居底部中心世界 Y（两区块交界偏下方）。</summary>
  public const float RelocatedSmallHouseBottomCenterY = 928f;
}
