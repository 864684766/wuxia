using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 宝箱纹理后处理：去黑底并保持本体不透明。
/// </summary>
public static class TreasureChestTextureProcessor
{
  /// <summary>
  /// 处理宝箱精灵表。
  /// </summary>
  /// <param name="source">原始纹理。</param>
  /// <param name="device">图形设备。</param>
  /// <returns>处理后的纹理。</returns>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    var pixels = ReadPixels(source);
    ApplyAlphaKey(pixels);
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
      pixels[i] = EvaluatePixel(pixels[i]);
  }

  private static Color EvaluatePixel(Color color)
  {
    if (TreasureChestDarkBackgroundEvaluator.IsBackground(color))
      return Color.Transparent;
    return new Color(color.R, color.G, color.B, (byte)255);
  }

  private static Texture2D CreateTexture(
    GraphicsDevice device,
    int width,
    int height,
    Color[] pixels)
  {
    var texture = new Texture2D(device, width, height);
    texture.SetData(pixels);
    return texture;
  }
}
