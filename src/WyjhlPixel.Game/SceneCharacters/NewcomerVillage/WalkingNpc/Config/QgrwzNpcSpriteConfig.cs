namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

/// <summary>
/// 乞丐老人精灵表（1254×1254，3×3：下/上/左行走，右向水平翻转）。
/// </summary>
public static class QgrwzNpcSpriteConfig
{
  /// <summary>网格列数。</summary>
  public const int GridColumns = 3;

  /// <summary>网格行数。</summary>
  public const int GridRows = 3;

  /// <summary>纹理宽。</summary>
  public const int TextureWidthPixels = 1254;

  /// <summary>纹理高。</summary>
  public const int TextureHeightPixels = 1254;

  /// <summary>单格宽。</summary>
  public const int CellWidthPixels = TextureWidthPixels / GridColumns;

  /// <summary>单格高。</summary>
  public const int CellHeightPixels = TextureHeightPixels / GridRows;

  /// <summary>每方向行走帧数。</summary>
  public const int FramesPerDirection = 3;

  /// <summary>朝下行走行。</summary>
  public const int DownRowIndex = 0;

  /// <summary>朝上行走行。</summary>
  public const int UpRowIndex = 1;

  /// <summary>朝左行走行（右向翻转）。</summary>
  public const int LeftRowIndex = 2;

  /// <summary>站立/待机列。</summary>
  public const int IdleColumnIndex = 1;
}
