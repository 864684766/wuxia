namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 建筑贴地阴影（锚定可见地基线）。
/// </summary>
public static class NewcomerVillageBuildingShadowSpriteConfig
{
  /// <summary>相对建筑占位的宽度倍率。</summary>
  public const float WidthScale = 1.02f;

  /// <summary>阴影高度相对建筑显示高度的比例。</summary>
  public const float HeightRatioOfBuilding = 0.16f;

  /// <summary>阴影世界高度下限。</summary>
  public const float MinShadowHeightWorld = 8f;

  /// <summary>阴影世界高度上限。</summary>
  public const float MaxShadowHeightWorld = 28f;

  /// <summary>顶边相对脚底中心的 X 偏移。</summary>
  public const float TopAnchorOffsetWorldX = 3f;

  /// <summary>
  /// 顶边相对可见地基的 Y 偏移（负值=上移，与建筑底缘零间距贴合）。
  /// </summary>
  public const float TopAnchorOverlapWorldY = -10f;

  /// <summary>底行近白地皮像素亮度下限（RGB 均 ≥ 此值视为留白）。</summary>
  public const int GroundBleedMinChannel = 200;

  /// <summary>行内近白像素占比达到此值则视为地皮留白行并跳过。</summary>
  public const float GroundBleedMajorityRatio = 0.7f;

  /// <summary>
  /// 地基行不透明像素占行宽比例下限（跳过抠图后底缘稀疏描边行）。
  /// </summary>
  public const float FoundationRowMinOpaqueCoverageRatio = 0.5f;

  /// <summary>绘制层。</summary>
  public static readonly BuildingShadowPaintLayerEntry[] PaintLayers =
  {
    new(1.08f, 0.55f),
    new(0.94f, 1.0f),
  };
}
