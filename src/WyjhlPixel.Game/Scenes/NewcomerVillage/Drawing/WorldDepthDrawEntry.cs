namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 世界层深度排序绘制项。
/// </summary>
/// <param name="SortY">排序用世界 Y（脚底）。</param>
/// <param name="LayerDepth">SpriteBatch 层深度。</param>
/// <param name="Kind">绘制类型。</param>
/// <param name="ItemIndex">实体索引（建筑或宝箱有效）。</param>
public readonly record struct WorldDepthDrawEntry(
  float SortY,
  float LayerDepth,
  WorldDepthDrawKind Kind,
  int ItemIndex);
