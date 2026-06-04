using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农妇各帧纹理空间裁剪矩形（抠图后实测）。
/// </summary>
public static class NewcomerVillageWomanFarmerSpriteTrimFrameRects
{
  /// <summary>三帧绝对源矩形。</summary>
  public static readonly Rectangle[] TextureRects =
  {
    new(290, 294, 157, 266),
    new(533, 281, 168, 279),
    new(788, 296, 162, 264),
  };

  /// <summary>
  /// 取帧纹理矩形。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <returns>绝对源矩形。</returns>
  public static Rectangle Get(int frameIndex)
  {
    return TextureRects[Clamp(frameIndex)];
  }

  private static int Clamp(int frameIndex)
  {
    if (frameIndex < 0)
      return 0;
    if (frameIndex >= TextureRects.Length)
      return TextureRects.Length - 1;
    return frameIndex;
  }
}
