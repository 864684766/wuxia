using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Core.Graphics;

/// <summary>
/// 在 GPU 上创建可缩放的软椭圆阴影贴图。
/// </summary>
public static class SoftEllipseShadowTextureBuilder
{
  /// <summary>
  /// 按默认配置构建阴影贴图。
  /// </summary>
  /// <param name="device">图形设备。</param>
  /// <returns>椭圆渐变纹理。</returns>
  public static Texture2D Build(GraphicsDevice device)
  {
    int w = SoftEllipseShadowTextureConfig.Width;
    int h = SoftEllipseShadowTextureConfig.Height;
    var pixels = SoftEllipseShadowTexturePixelBufferBuilder.Build(w, h);
    return Upload(device, w, h, pixels);
  }

  private static Texture2D Upload(
    GraphicsDevice device,
    int width,
    int height,
    Microsoft.Xna.Framework.Color[] pixels)
  {
    var tex = new Texture2D(device, width, height);
    tex.SetData(pixels);
    return tex;
  }
}
