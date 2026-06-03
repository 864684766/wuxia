using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 碰撞底图像素缓存（与底图世界坐标对齐）。
/// </summary>
public sealed class MapCollisionPixelBuffer
{
  /// <summary>底图宽（世界像素）。</summary>
  public int BaseMapWidth { get; }

  /// <summary>底图高（世界像素）。</summary>
  public int BaseMapHeight { get; }

  /// <summary>碰撞图宽。</summary>
  public int CollisionWidth { get; }

  /// <summary>碰撞图高。</summary>
  public int CollisionHeight { get; }

  /// <summary>分析格子边长。</summary>
  public int TileSize { get; }

  private readonly Color[] _pixels;

  /// <summary>
  /// 创建碰撞像素缓存。
  /// </summary>
  /// <param name="pixels">碰撞图 RGBA 数组。</param>
  /// <param name="collisionWidth">碰撞图宽。</param>
  /// <param name="collisionHeight">碰撞图高。</param>
  /// <param name="baseMapWidth">底图宽。</param>
  /// <param name="baseMapHeight">底图高。</param>
  /// <param name="tileSize">分析格子边长。</param>
  public MapCollisionPixelBuffer(
    Color[] pixels,
    int collisionWidth,
    int collisionHeight,
    int baseMapWidth,
    int baseMapHeight,
    int tileSize)
  {
    _pixels = pixels;
    CollisionWidth = collisionWidth;
    CollisionHeight = collisionHeight;
    BaseMapWidth = baseMapWidth;
    BaseMapHeight = baseMapHeight;
    TileSize = tileSize;
  }

  /// <summary>
  /// 读取碰撞图纹理像素。
  /// </summary>
  /// <param name="px">碰撞图 X。</param>
  /// <param name="py">碰撞图 Y。</param>
  /// <returns>像素颜色。</returns>
  public Color GetCollisionPixel(int px, int py)
  {
    return _pixels[py * CollisionWidth + px];
  }
}
