using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农妇各帧纹理空间裁剪矩形（210×140 PNG 实测，脚底 y=94）。
/// </summary>
public static class NewcomerVillageWomanFarmerSpriteTrimFrameRects
{
  /// <summary>三帧绝对源矩形。</summary>
  public static readonly Rectangle[] TextureRects =
  {
    new(48, 49, 28, 46),
    new(89, 47, 29, 48),
    new(132, 49, 30, 46),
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
