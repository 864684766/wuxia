namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 区块 S091 客栈摆放参数（入口对接南侧村道）。
/// </summary>
public static class NewcomerVillageBuildingSector091InnPlacementConfig
{
  /// <summary>客栈精灵编号（buildSprites #14）。</summary>
  public const int InnSpriteId = 14;

  /// <summary>客栈基准底部中心 X（S091 初址）。</summary>
  public const float InnBaseBottomCenterX = 642f;

  /// <summary>向右微调像素（贴近村道）。</summary>
  public const float InnRightwardOffsetPixels = 25f;

  /// <summary>客栈底部中心世界 X。</summary>
  public const float InnBottomCenterX =
    InnBaseBottomCenterX + InnRightwardOffsetPixels;

  /// <summary>客栈底部中心世界 Y。</summary>
  public const float InnBottomCenterY = 810f;
}
