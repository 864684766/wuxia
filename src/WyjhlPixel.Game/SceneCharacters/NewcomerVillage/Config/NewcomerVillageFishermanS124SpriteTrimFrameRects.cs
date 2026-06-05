using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 钓翁各帧裁剪矩形（230×66 精灵表实测）。
/// </summary>
public static class NewcomerVillageFishermanS124SpriteTrimFrameRects
{
  /// <summary>四帧甩竿动画源矩形。</summary>
  public static readonly Rectangle[] TextureRects =
  {
    new(6, 14, 34, 39),
    new(65, 5, 32, 48),
    new(124, 15, 40, 38),
    new(186, 14, 29, 39),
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
