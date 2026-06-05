using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 道士 S100 各帧裁剪矩形（230×153 白底 PNG 实测，四帧统一 25×46）。
/// </summary>
public static class NewcomerVillageTaoistS100SpriteTrimFrameRects
{
  /// <summary>单帧统一宽。</summary>
  public const int UniformFrameWidth = 25;

  /// <summary>单帧统一高。</summary>
  public const int UniformFrameHeight = 46;

  /// <summary>四帧摸胡子动画源矩形（紧贴角色，脚底贴裁剪框底边）。</summary>
  public static readonly Rectangle[] TextureRects =
  {
    new(42, 53, UniformFrameWidth, UniformFrameHeight),
    new(82, 53, UniformFrameWidth, UniformFrameHeight),
    new(122, 53, UniformFrameWidth, UniformFrameHeight),
    new(162, 53, UniformFrameWidth, UniformFrameHeight),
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
