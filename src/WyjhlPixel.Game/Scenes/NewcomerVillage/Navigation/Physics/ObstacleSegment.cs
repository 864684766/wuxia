using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 不可走区域边界线段（世界坐标），法线指向可走侧。
/// </summary>
public readonly struct ObstacleSegment
{
  /// <summary>线段起点。</summary>
  public Vector2 Start { get; }

  /// <summary>线段终点。</summary>
  public Vector2 End { get; }

  /// <summary>单位法线，指向可走区域。</summary>
  public Vector2 Normal { get; }

  /// <summary>
  /// 创建障碍线段。
  /// </summary>
  /// <param name="start">起点。</param>
  /// <param name="end">终点。</param>
  /// <param name="normal">可走侧法线（将归一化）。</param>
  public ObstacleSegment(Vector2 start, Vector2 end, Vector2 normal)
  {
    Start = start;
    End = end;
    Normal = NormalizeOrFallback(normal);
  }

  private static Vector2 NormalizeOrFallback(Vector2 n)
  {
    if (n.LengthSquared() < 1e-6f)
      return new Vector2(0f, -1f);
    return Vector2.Normalize(n);
  }
}
