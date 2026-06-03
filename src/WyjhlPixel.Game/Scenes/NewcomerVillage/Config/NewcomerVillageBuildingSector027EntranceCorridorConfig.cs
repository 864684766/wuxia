namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// S027 大宅（buildSprites #0）入口走廊格范围（强制可走，仅门洞与北侧村道）。
/// </summary>
public static class NewcomerVillageBuildingSector027EntranceCorridorConfig
{
  /// <summary>北侧村道至门洞前路径最小列。</summary>
  public const int PathApproachMinTileX = 27;

  /// <summary>北侧村道至门洞前路径最大列。</summary>
  public const int PathApproachMaxTileX = 28;

  /// <summary>北侧村道至门洞前路径最小行。</summary>
  public const int PathApproachMinTileY = 23;

  /// <summary>北侧村道至门洞前路径最大行（不含建筑本体 ty≥27）。</summary>
  public const int PathApproachMaxTileY = 26;

  /// <summary>门洞最小列。</summary>
  public const int DoorMinTileX = 27;

  /// <summary>门洞最大列。</summary>
  public const int DoorMaxTileX = 28;

  /// <summary>门洞行（建筑顶边 ty=27）。</summary>
  public const int DoorTileY = 27;
}
