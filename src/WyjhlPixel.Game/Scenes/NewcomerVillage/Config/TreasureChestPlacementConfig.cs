using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 新手村宝箱摆放配置。
/// </summary>
public static class TreasureChestPlacementConfig
{
  /// <summary>图 4：S022 区块树下宝箱底部中心。</summary>
  public static readonly Vector2 NorthRiverChestPosition = new(1020f, 160f);

  /// <summary>图 2：S144 区块右下树林宝箱底部中心。</summary>
  public static readonly Vector2 SouthEastChestPosition = new(1155f, 1227f);

  /// <summary>全部宝箱。</summary>
  public static readonly TreasureChestEntry[] Chests =
  {
    new(0, NorthRiverChestPosition, TreasureChestState.Closed, "north-river-cache"),
    new(1, SouthEastChestPosition, TreasureChestState.Closed, "south-east-cache"),
  };
}
