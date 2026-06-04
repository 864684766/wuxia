using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 场景人物精灵加载后处理（近白底抠图，与 UserRole 规则一致）。
/// </summary>
public static class SceneCharacterSpriteTextureProcessor
{
  /// <summary>
  /// 去除近白背景并清理描边光晕。
  /// </summary>
  /// <param name="source">原始纹理。</param>
  /// <param name="device">图形设备。</param>
  /// <returns>处理后的纹理。</returns>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    var pixels = ReadPixels(source);
    ApplyAlphaKey(pixels);
    UserRoleEdgeHaloStripper.Strip(pixels, source.Width, source.Height);
    return CreateTexture(device, source.Width, source.Height, pixels);
  }

  private static Color[] ReadPixels(Texture2D source)
  {
    var pixels = new Color[source.Width * source.Height];
    source.GetData(pixels);
    return pixels;
  }

  private static void ApplyAlphaKey(Color[] pixels)
  {
    for (int i = 0; i < pixels.Length; i++)
      pixels[i] = UserRoleAlphaKeyEvaluator.Evaluate(pixels[i]);
  }

  private static Texture2D CreateTexture(
    GraphicsDevice device,
    int width,
    int height,
    Color[] pixels)
  {
    var tex = new Texture2D(device, width, height);
    tex.SetData(pixels);
    return tex;
  }
}
