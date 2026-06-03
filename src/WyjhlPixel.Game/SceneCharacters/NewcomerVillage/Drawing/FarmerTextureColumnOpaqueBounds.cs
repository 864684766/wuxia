namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农夫精灵表单列不透明像素包围盒。
/// </summary>
/// <param name="MinX">最小 X。</param>
/// <param name="MinY">最小 Y。</param>
/// <param name="MaxX">最大 X。</param>
/// <param name="MaxY">最大 Y。</param>
internal readonly record struct FarmerTextureColumnOpaqueBounds(
  int MinX,
  int MinY,
  int MaxX,
  int MaxY)
{
  /// <summary>脚点行中心 X。</summary>
  internal int FootCenterX => (MinX + MaxX) / 2;

  /// <summary>脚点行 Y（包围盒底边）。</summary>
  internal int FootY => MaxY;
}
