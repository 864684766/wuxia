using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 从碰撞底图纹理构建像素缓存。
/// </summary>
public static class MapCollisionPixelBufferBuilder
{
  /// <summary>
  /// 读取纹理并创建缓存。
  /// </summary>
  /// <param name="baseMap">村落地图（决定世界尺寸）。</param>
  /// <param name="collisionMap">碰撞底图纹理。</param>
  /// <returns>像素缓存。</returns>
  public static MapCollisionPixelBuffer Build(
    Texture2D baseMap,
    Texture2D collisionMap)
  {
    var pixels = ReadPixels(collisionMap);
    int tileSize = MapAnalysisConfig.TileSize;
    return new MapCollisionPixelBuffer(
      pixels,
      collisionMap.Width,
      collisionMap.Height,
      baseMap.Width,
      baseMap.Height,
      tileSize);
  }

  private static Color[] ReadPixels(Texture2D texture)
  {
    var pixels = new Color[texture.Width * texture.Height];
    texture.GetData(pixels);
    return pixels;
  }
}
