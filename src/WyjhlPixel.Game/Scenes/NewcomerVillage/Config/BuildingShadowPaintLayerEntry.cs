namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 单层建筑贴地阴影绘制参数（由外到内叠加）。
/// </summary>
/// <param name="WidthScaleMultiplier">相对基础宽度的倍率。</param>
/// <param name="AlphaMultiplier">相对基色的 Alpha 倍率（0–1）。</param>
public readonly record struct BuildingShadowPaintLayerEntry(
  float WidthScaleMultiplier,
  float AlphaMultiplier);
