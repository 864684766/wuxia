using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫各帧纹理空间裁剪矩形（含列偏移，抠图后实测）。
/// </summary>
public static class NewcomerVillageFarmerSpriteTrimFrameRects
{
  /// <summary>三帧绝对源矩形（抠图后实测，三帧在 1536×1024 中非等宽分布）。</summary>
  public static readonly Rectangle[] TextureRects =
  {
    new(335, 364, 227, 293),
    new(616, 363, 242, 294),
    new(941, 364, 231, 293),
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
