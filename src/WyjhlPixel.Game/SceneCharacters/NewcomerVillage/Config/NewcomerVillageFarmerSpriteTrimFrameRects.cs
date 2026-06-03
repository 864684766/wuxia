using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫各帧纹理空间裁剪矩形（含列偏移，抠图后实测）。
/// </summary>
public static class NewcomerVillageFarmerSpriteTrimFrameRects
{
  /// <summary>三帧绝对源矩形（X 已含 0/512/1024 列偏移）。</summary>
  public static readonly Rectangle[] TextureRects =
  {
    new(102, 256, 365, 494),
    new(541, 246, 407, 504),
    new(1049, 256, 371, 494),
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
