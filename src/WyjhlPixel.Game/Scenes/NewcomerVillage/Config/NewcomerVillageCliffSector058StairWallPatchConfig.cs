namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// S058 木台阶顶 lip 东西侧 rectLip 墙补丁参数（与 JSON blockPatches 同步）。
/// </summary>
public static class NewcomerVillageCliffSector058StairWallPatchConfig
{
  /// <summary>rectLip 密集村道豁免下限。</summary>
  public const int WallDensePathMinCount = 32;

  /// <summary>西侧 lip 墙最小列。</summary>
  public const int WestWallMinTileX = 114;

  /// <summary>西侧 lip 墙最大列。</summary>
  public const int WestWallMaxTileX = 117;

  /// <summary>西侧 lip 墙行 ty（单行贴 lip）。</summary>
  public const int WestWallTileY = 63;

  /// <summary>东侧竖墙最小列。</summary>
  public const int EastWallMinTileX = 121;

  /// <summary>东侧竖墙最大列。</summary>
  public const int EastWallMaxTileX = 122;

  /// <summary>东侧竖墙行 ty（台阶顶平台单行）。</summary>
  public const int EastWallTileY = 61;

  /// <summary>东侧 lip 最小列。</summary>
  public const int EastLipMinTileX = 123;

  /// <summary>东侧 lip 最大列。</summary>
  public const int EastLipMaxTileX = 125;

  /// <summary>东侧 lip 行 ty（单行贴 lip）。</summary>
  public const int EastLipTileY = 63;
}
