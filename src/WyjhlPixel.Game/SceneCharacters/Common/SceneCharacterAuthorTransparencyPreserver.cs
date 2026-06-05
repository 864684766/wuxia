using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 保留美术在原图中手绘的透明区域（腿缝、杖缝等），后处理不得填回不透明。
/// </summary>
public static class SceneCharacterAuthorTransparencyPreserver
{
  /// <summary>低于此 Alpha 视为作者刻意留空（与抠图管线一致）。</summary>
  public const byte TransparentAlphaThreshold = 8;

  /// <summary>
  /// 记录加载时即为透明的像素（按纹理坐标一一对应）。
  /// </summary>
  public static bool[] Capture(Color[] pixels)
  {
    var mask = new bool[pixels.Length];
    for (int i = 0; i < pixels.Length; i++)
      mask[i] = pixels[i].A < TransparentAlphaThreshold;
    return mask;
  }

  /// <summary>
  /// 将作者透明区强制还原为全透明（在全部后处理完成后调用）。
  /// </summary>
  public static void Restore(Color[] pixels, bool[] authorTransparent)
  {
    for (int i = 0; i < pixels.Length; i++)
    {
      if (!authorTransparent[i])
        continue;
      pixels[i] = Color.Transparent;
    }
  }

  /// <summary>
  /// 是否属于作者透明区。
  /// </summary>
  public static bool IsAuthorTransparent(bool[]? authorTransparent, int index)
  {
    return authorTransparent != null
      && index >= 0
      && index < authorTransparent.Length
      && authorTransparent[index];
  }
}
