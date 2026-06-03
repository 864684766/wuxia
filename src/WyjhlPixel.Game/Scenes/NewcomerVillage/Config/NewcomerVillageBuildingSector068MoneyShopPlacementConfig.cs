namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 区块 S068 钱庄摆放参数（入口对接南侧村道）。
/// </summary>
public static class NewcomerVillageBuildingSector068MoneyShopPlacementConfig
{
  /// <summary>钱庄精灵编号（buildSprites #13）。</summary>
  public const int MoneyShopSpriteId = 13;

  /// <summary>钱庄基准底部中心 X（S068 初址）。</summary>
  public const float MoneyShopBaseBottomCenterX = 799f;

  /// <summary>钱庄基准底部中心 Y（S068 初址）。</summary>
  public const float MoneyShopBaseBottomCenterY = 626f;

  /// <summary>向右微调像素（靠近东侧村道）。</summary>
  public const float MoneyShopRightwardOffsetPixels = 140f;

  /// <summary>向下微调像素（贴近南侧村道）。</summary>
  public const float MoneyShopDownwardOffsetPixels = 40f;

  /// <summary>钱庄底部中心世界 X。</summary>
  public const float MoneyShopBottomCenterX =
    MoneyShopBaseBottomCenterX + MoneyShopRightwardOffsetPixels;

  /// <summary>钱庄底部中心世界 Y。</summary>
  public const float MoneyShopBottomCenterY =
    MoneyShopBaseBottomCenterY + MoneyShopDownwardOffsetPixels;
}
