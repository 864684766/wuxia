using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫各帧裁剪矩形（230×153 精灵表实测）。
/// </summary>
public static class NewcomerVillageFarmerSpriteTrimFrameRects
{
  /// <summary>三帧呼吸动画源矩形。</summary>
  public static readonly Rectangle[] TextureRects =
  {
    new(51, 54, 33, 45),
    new(93, 54, 35, 45),
    new(141, 54, 34, 45),
  };

  /// <summary>取帧纹理矩形。</summary>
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
