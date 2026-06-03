using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 建筑精灵表加载后处理（抠底 + 描边清除 + 不透明强化）。
/// </summary>
public static class BuildingSpriteTextureProcessor
{
  /// <summary>
  /// 处理 buildSprites 纹理。
  /// </summary>
  /// <param name="source">原始纹理。</param>
  /// <param name="device">图形设备。</param>
  /// <returns>处理后的纹理。</returns>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    var pixels = ReadPixels(source);
    ApplyAlphaKey(pixels);
    BuildingSpriteEdgeAlphaStripper.Strip(pixels, source.Width, source.Height);
    BuildingSpriteHaloStripPassRunner.Run(pixels, source.Width, source.Height);
    BuildingSpriteChromaStripPassRunner.Run(pixels, source.Width, source.Height);
    BuildingSpriteOpaqueBodyEnforcer.Enforce(pixels);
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
      pixels[i] = BuildingPixelAlphaKeyEvaluator.Evaluate(pixels[i]);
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
