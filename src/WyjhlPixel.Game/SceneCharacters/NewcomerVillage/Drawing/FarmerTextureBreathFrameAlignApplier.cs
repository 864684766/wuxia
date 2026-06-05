using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 将农夫呼吸三列脚点对齐到参考坐标。
/// </summary>
internal static class FarmerTextureBreathFrameAlignApplier
{
  /// <summary>
  /// 对齐全部呼吸列。
  /// </summary>
  /// <param name="pixels">已抠图的像素缓冲（原地改写）。</param>
  /// <param name="textureWidth">纹理宽。</param>
  /// <param name="textureHeight">纹理高。</param>
  internal static void Apply(Color[] pixels, int textureWidth, int textureHeight)
  {
    int cw = NewcomerVillageFarmerSpriteUniformTrimConfig.UniformWidthPixels;
    for (int i = 0; i < NewcomerVillageFarmerSpriteConfig.BreathFrameCount; i++)
      AlignColumn(pixels, textureWidth, textureHeight, i, cw);
  }

  private static void AlignColumn(
    Color[] pixels,
    int textureWidth,
    int textureHeight,
    int columnIndex,
    int columnWidth)
  {
    var bounds = FarmerTextureColumnOpaqueBoundsScanner.Scan(
      pixels, textureWidth, columnIndex, columnWidth);
    if (bounds is null)
      return;
    var foot = FarmerTextureColumnFootCenterResolver.Resolve(
      pixels, textureWidth, bounds.Value);
    var offset = FarmerTextureColumnAlignOffsetCalculator.Calculate(foot);
    var columnCopy = CopyPixels(pixels);
    FarmerTextureColumnPixelsClearer.Clear(pixels, textureWidth, columnIndex, columnWidth);
    FarmerTextureColumnPixelsShifter.Shift(
      columnCopy, pixels, textureWidth, textureHeight, columnIndex, columnWidth, offset);
  }

  private static Color[] CopyPixels(Color[] pixels)
  {
    var copy = new Color[pixels.Length];
    System.Array.Copy(pixels, copy, pixels.Length);
    return copy;
  }
}
