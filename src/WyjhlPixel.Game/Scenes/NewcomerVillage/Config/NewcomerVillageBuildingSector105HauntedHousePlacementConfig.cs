namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 区块 S105/S104 交界鬼屋摆放参数（东南草地，入口贴近村道）。
/// </summary>
public static class NewcomerVillageBuildingSector105HauntedHousePlacementConfig
{
  /// <summary>鬼屋精灵编号（见 <see cref="NewcomerVillageHauntedHouseSpriteConfig"/>）。</summary>
  public const int HauntedHouseSpriteId = NewcomerVillageHauntedHouseSpriteConfig.SpriteId;

  /// <summary>鬼屋底部中心世界 X。</summary>
  public const float HauntedHouseBottomCenterX = 851f;

  /// <summary>迁建前底部中心 Y（S105/S093 交界原址）。</summary>
  public const float HauntedHouseBaseBottomCenterY = 863f;

  /// <summary>向下微调像素（贴近 S104/S105 村道）。</summary>
  public const float HauntedHouseDownwardOffsetPixels = 30f;

  /// <summary>鬼屋底部中心世界 Y。</summary>
  public const float HauntedHouseBottomCenterY =
    HauntedHouseBaseBottomCenterY + HauntedHouseDownwardOffsetPixels;
}
