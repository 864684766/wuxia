using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 由碰撞图绿色标记生成底图前景覆盖纹理。
/// </summary>
public static class ForegroundOverlayTextureBuilder
{
  /// <summary>
  /// 构建只包含绿色标记区域底图像素的透明纹理。
  /// </summary>
  /// <param name="baseMap">底图。</param>
  /// <param name="collisionMap">碰撞图。</param>
  /// <param name="device">图形设备。</param>
  /// <returns>前景覆盖纹理。</returns>
  public static Texture2D Build(
    Texture2D baseMap,
    Texture2D collisionMap,
    GraphicsDevice device)
  {
    var basePixels = ReadPixels(baseMap);
    var collisionPixels = ReadPixels(collisionMap);
    var overlay = BuildOverlayPixels(baseMap, collisionMap, basePixels, collisionPixels);
    return CreateTexture(device, baseMap.Width, baseMap.Height, overlay);
  }

  private static Color[] ReadPixels(Texture2D texture)
  {
    var pixels = new Color[texture.Width * texture.Height];
    texture.GetData(pixels);
    return pixels;
  }

  private static Color[] BuildOverlayPixels(
    Texture2D baseMap,
    Texture2D collisionMap,
    Color[] basePixels,
    Color[] collisionPixels)
  {
    var overlay = new Color[basePixels.Length];
    for (int y = 0; y < baseMap.Height; y++)
      FillOverlayRow(baseMap, collisionMap, basePixels, collisionPixels, overlay, y);
    return overlay;
  }

  private static void FillOverlayRow(
    Texture2D baseMap,
    Texture2D collisionMap,
    Color[] basePixels,
    Color[] collisionPixels,
    Color[] overlay,
    int y)
  {
    for (int x = 0; x < baseMap.Width; x++)
      overlay[y * baseMap.Width + x] = ResolveOverlayPixel(
        baseMap, collisionMap, basePixels, collisionPixels, x, y);
  }

  private static Color ResolveOverlayPixel(
    Texture2D baseMap,
    Texture2D collisionMap,
    Color[] basePixels,
    Color[] collisionPixels,
    int x,
    int y)
  {
    var marker = ReadCollisionMarker(baseMap, collisionMap, collisionPixels, x, y);
    if (!MapCollisionForegroundGreenPixelClassifier.IsForegroundGreen(marker))
      return Color.Transparent;
    return basePixels[y * baseMap.Width + x];
  }

  private static Color ReadCollisionMarker(
    Texture2D baseMap,
    Texture2D collisionMap,
    Color[] collisionPixels,
    int x,
    int y)
  {
    var (px, py) = MapCollisionMaskUvMapper.Map(
      x,
      y,
      baseMap.Width,
      baseMap.Height,
      collisionMap.Width,
      collisionMap.Height);
    if (MapCollisionMaskOutOfBoundsChecker.IsOutOfBounds(
          px, py, collisionMap.Width, collisionMap.Height))
      return Color.Transparent;
    return collisionPixels[py * collisionMap.Width + px];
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
