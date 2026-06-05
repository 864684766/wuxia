using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 将农夫呼吸三列按不透明区域水平居中（减轻切帧脸部左右跳）。
/// </summary>
internal static class FarmerTextureBreathFrameCenterXAlignApplier
{
  /// <summary>
  /// 对齐全部呼吸列（仅 X，不改动 Y）。
  /// </summary>
  /// <param name="pixels">已抠图像素。</param>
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
    var offset = FarmerTextureColumnCenterXOffsetCalculator.Calculate(bounds.Value);
    if (offset.X == 0)
      return;
    var copy = CopyPixels(pixels);
    FarmerTextureColumnPixelsClearer.Clear(pixels, textureWidth, columnIndex, columnWidth);
    FarmerTextureColumnPixelsShifter.Shift(
      copy, pixels, textureWidth, textureHeight, columnIndex, columnWidth, offset);
  }

  private static Color[] CopyPixels(Color[] pixels)
  {
    var copy = new Color[pixels.Length];
    System.Array.Copy(pixels, copy, pixels.Length);
    return copy;
  }
}
