using System;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 启动时输出视觉底图与碰撞底图尺寸（排查 UV 形变与偏移）。
/// </summary>
public static class MapPhysicsCollisionMapSizeLogger
{
  /// <summary>
  /// 打印两张纹理宽高及长宽比。
  /// </summary>
  /// <param name="baseMap">村落地图。</param>
  /// <param name="collisionMap">碰撞底图。</param>
  public static void Log(Texture2D baseMap, Texture2D collisionMap)
  {
    LogHeader();
    LogMap("视觉底图 baseMap", baseMap.Width, baseMap.Height);
    LogMap("碰撞底图 collisionMap", collisionMap.Width, collisionMap.Height);
    LogAspectRatio(baseMap, collisionMap);
    LogOffsetHint();
  }

  private static void LogHeader()
  {
    Console.WriteLine("[MapPhysics] 碰撞底图与视觉底图尺寸核对");
  }

  private static void LogMap(string label, int width, int height)
  {
    Console.WriteLine(
      $"[MapPhysics] {label}: Width={width}, Height={height}");
  }

  private static void LogAspectRatio(Texture2D baseMap, Texture2D collisionMap)
  {
    float baseAspect = Aspect(baseMap.Width, baseMap.Height);
    float collisionAspect = Aspect(collisionMap.Width, collisionMap.Height);
    bool match = Math.Abs(baseAspect - collisionAspect) < 0.001f;
    Console.WriteLine(
      $"[MapPhysics] 长宽比 base={baseAspect:F4} collision={collisionAspect:F4} 一致={match}");
  }

  private static float Aspect(int width, int height)
  {
    return (float)width / height;
  }

  private static void LogOffsetHint()
  {
    float y = Config.NewcomerVillagePlayerPhysicsConfig.CollisionMaskOffsetY;
    Console.WriteLine(
      $"[MapPhysics] 当前 CollisionMaskOffsetY={y}（正值=阻挡区上移）");
  }
}
