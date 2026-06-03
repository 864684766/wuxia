namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 区块 S116/S117 杂货铺摆放参数（南侧草地，入口贴近村道）。
/// </summary>
public static class NewcomerVillageBuildingSector117GroceryPlacementConfig
{
  /// <summary>杂货铺精灵编号（buildSprites #12）。</summary>
  public const int GrocerySpriteId = 12;

  /// <summary>杂货铺底部中心世界 X。</summary>
  public const float GroceryBottomCenterX = 851f;

  /// <summary>杂货铺基准底部中心 Y（S117 初址）。</summary>
  public const float GroceryBaseBottomCenterY = 1015f;

  /// <summary>向下微调像素（靠近 S116/S117 村道）。</summary>
  public const float GroceryDownwardOffsetPixels = 40f;

  /// <summary>杂货铺底部中心世界 Y。</summary>
  public const float GroceryBottomCenterY =
    GroceryBaseBottomCenterY + GroceryDownwardOffsetPixels;
}
