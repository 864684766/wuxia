using System;
using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 将世界线段转为世界空间填充矩形（用于 1px 白贴图绘制）。
/// </summary>
public static class WalkabilityDebugWorldLineRectBuilder
{
  /// <summary>
  /// 构建世界空间线段矩形。
  /// </summary>
  /// <param name="worldStart">世界起点。</param>
  /// <param name="worldEnd">世界终点。</param>
  /// <param name="thickness">线宽（世界像素）。</param>
  /// <returns>填充矩形。</returns>
  public static Rectangle Build(
    Vector2 worldStart,
    Vector2 worldEnd,
    int thickness)
  {
    int x0 = (int)MathF.Round(worldStart.X);
    int y0 = (int)MathF.Round(worldStart.Y);
    int x1 = (int)MathF.Round(worldEnd.X);
    int y1 = (int)MathF.Round(worldEnd.Y);
    return BuildFromPoints(x0, y0, x1, y1, thickness);
  }

  private static Rectangle BuildFromPoints(
    int x0,
    int y0,
    int x1,
    int y1,
    int thickness)
  {
    if (Math.Abs(x1 - x0) >= Math.Abs(y1 - y0))
      return BuildHorizontal(x0, x1, y0, thickness);
    return BuildVertical(x0, y0, y1, thickness);
  }

  private static Rectangle BuildHorizontal(int x0, int x1, int y, int thickness)
  {
    int left = Math.Min(x0, x1);
    int width = Math.Max(1, Math.Abs(x1 - x0));
    return new Rectangle(left, y - thickness / 2, width, thickness);
  }

  private static Rectangle BuildVertical(int x, int y0, int y1, int thickness)
  {
    int top = Math.Min(y0, y1);
    int height = Math.Max(1, Math.Abs(y1 - y0));
    return new Rectangle(x - thickness / 2, top, thickness, height);
  }
}
