using System;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 输出碰撞 PNG 直接提取的边界线段统计。
/// </summary>
public static class MapPhysicsCollisionBitmapBoundaryLogger
{
  /// <summary>
  /// 打印纹理尺寸与线段数量。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="segments">边界线段。</param>
  public static void Log(
    MapCollisionPixelBuffer buffer,
    WalkabilityBoundarySegment[] segments)
  {
    Console.WriteLine("[MapPhysics] 边界来源=VillageBaseMap_Collision.png 像素交界");
    Console.WriteLine(
      $"[MapPhysics] 碰撞纹理 {buffer.CollisionWidth}x{buffer.CollisionHeight} " +
      $"→ 世界 {buffer.BaseMapWidth}x{buffer.BaseMapHeight}");
    Console.WriteLine(
      $"[MapPhysics] 物理障碍线段数={segments.Length}");
  }
}
