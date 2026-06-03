using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// UserRole 纹理加载后处理（抠底 + 描边清除）。
/// </summary>
public static class UserRoleTextureProcessor
{
  /// <summary>
  /// 去除 UserRole 近白底，本体保持不透明。
  /// </summary>
  /// <param name="source">原始纹理。</param>
  /// <param name="device">图形设备。</param>
  /// <returns>处理后的纹理。</returns>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    var pixels = ReadPixels(source);
    ApplyAlphaKey(pixels);
    UserRoleEdgeHaloStripper.Strip(pixels, source.Width, source.Height);
    UserRoleOpaqueBodyEnforcer.Enforce(pixels);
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
