namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 钓翁摆放参数（S046–S058 之间、靠东侧河流）。
/// </summary>
public static class NewcomerVillageFishermanS124PlacementConfig
{
  /// <summary>南侧区块（调试网格 S046）。</summary>
  public const int SectorIdSouth = 46;

  /// <summary>北侧区块（调试网格 S058）。</summary>
  public const int SectorIdNorth = 58;

  /// <summary>相对两区块中点的 X 偏移（正=向东/河；已含左移 5px）。</summary>
  public const float CenterOffsetWorldX = 47f;

  /// <summary>相对两区块中点的 Y 偏移（正=向南）。</summary>
  public const float CenterOffsetWorldY = 6f;
}
