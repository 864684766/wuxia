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
  /// 顶边相对可见地基的 Y 偏移（负值=上移吃进建筑 1–2 行）。
  /// </summary>
  public const float TopAnchorOverlapWorldY = -6f;

  /// <summary>绘制层。</summary>
  public static readonly BuildingShadowPaintLayerEntry[] PaintLayers =
  {
    new(1.08f, 0.55f),
    new(0.94f, 1.0f),
  };
}
