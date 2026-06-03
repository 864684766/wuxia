using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 计算列像素平移量，使脚点对齐参考帧。
/// </summary>
internal static class FarmerTextureColumnAlignOffsetCalculator
{
  /// <summary>
  /// 计算偏移。
  /// </summary>
  /// <param name="foot">当前脚点。</param>
  /// <returns>偏移 (dx,dy)。</returns>
  internal static Point Calculate(Point foot)
  {
    int dx = NewcomerVillageFarmerTextureAlignConfig.ReferenceFootX - foot.X;
    int dy = NewcomerVillageFarmerTextureAlignConfig.ReferenceFootY - foot.Y;
    return new Point(dx, dy);
  }
}
