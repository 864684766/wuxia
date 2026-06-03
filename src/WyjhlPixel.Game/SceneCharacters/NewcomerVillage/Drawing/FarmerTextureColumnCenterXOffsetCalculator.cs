using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 计算列水平居中所需的 X 偏移（Y 恒为 0）。
/// </summary>
internal static class FarmerTextureColumnCenterXOffsetCalculator
{
  /// <summary>
  /// 计算偏移。
  /// </summary>
  /// <param name="bounds">不透明包围盒。</param>
  /// <returns>仅含 dx 的偏移。</returns>
  internal static Point Calculate(FarmerTextureColumnOpaqueBounds bounds)
  {
    int centerX = (bounds.MinX + bounds.MaxX) / 2;
    int dx = NewcomerVillageFarmerTextureCenterXAlignConfig.ColumnCenterXPixels - centerX;
    return new Point(dx, 0);
  }
}
