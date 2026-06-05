namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 建筑与主角 Y 深度排序参数。
/// </summary>
public static class MapWorldDepthSortConfig
{
  /// <summary>判定贴近建筑底边时的 Y 容差（世界像素，仅底边附近生效）。</summary>
  public const float BuildingFootLineTolerancePixels = 2f;

  /// <summary>主角在建筑正前方时排序 Y 相对底边的抬升量。</summary>
  public const float PlayerInFrontSortEpsilon = 0.01f;

  /// <summary>主角与建筑水平重叠判定额外半宽（世界像素）。</summary>
  public const float PlayerHorizontalOverlapMarginPixels = 6f;

  /// <summary>判定主角在场景 NPC 正前方时的脚底 Y 容差（世界像素）。</summary>
  public const float SceneCharacterFootLineTolerancePixels = 2f;

  /// <summary>主角在场景 NPC 正前方时排序 Y 相对 NPC 脚点的抬升量。</summary>
  public const float PlayerInFrontOfSceneCharacterSortEpsilon = 0.01f;
}
