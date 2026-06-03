using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 将精灵表近白色背景转为透明（含预乘 Alpha）。
/// </summary>
public static class TextureAlphaKeyHelper
{
  /// <summary>
  /// 对纹理逐像素去除灰白底并返回新纹理。
  /// </summary>
  /// <param name="source">原始纹理。</param>
  /// <param name="device">图形设备。</param>
  /// <returns>带 Alpha 的新纹理。</returns>
  public static Texture2D RemoveNearWhiteBackground(
    Texture2D source,
    GraphicsDevice device)
  {
    var pixels = new Color[source.Width * source.Height];
    source.GetData(pixels);
    ApplyAlphaKey(pixels);
    return CreateTexture(device, source.Width, source.Height, pixels);
  }

  private static void ApplyAlphaKey(Color[] pixels)
  {
    for (int i = 0; i < pixels.Length; i++)
      pixels[i] = PixelAlphaKeyEvaluator.Evaluate(pixels[i]);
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
