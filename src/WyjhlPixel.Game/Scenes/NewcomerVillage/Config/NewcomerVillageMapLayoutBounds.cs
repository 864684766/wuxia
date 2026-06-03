namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 新手村底图可摆放建筑的安全边界（避开东侧河道）。
/// </summary>
public static class NewcomerVillageMapLayoutBounds
{
  /// <summary>建筑底部中心允许的最大 X（河道起始约在 900+）。</summary>
  public const float MaxBuildingX = 870f;

  /// <summary>建筑最小 X（避开左侧密林）。</summary>
  public const float MinBuildingX = 140f;

  /// <summary>建筑最小 Y。</summary>
  public const float MinBuildingY = 240f;

  /// <summary>建筑最大 Y（含 S116/S117 南侧杂货）。</summary>
  public const float MaxBuildingY = 1080f;
}
