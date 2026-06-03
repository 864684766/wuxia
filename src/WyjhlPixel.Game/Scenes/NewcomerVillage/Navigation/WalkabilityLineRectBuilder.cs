using System;
using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Camera;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 将世界线段转为屏幕像素矩形（用于 1px 白贴图绘制）。
/// </summary>
public static class WalkabilityLineRectBuilder
{
  /// <summary>
  /// 构建屏幕空间线段矩形。
  /// </summary>
  /// <param name="worldStart">世界起点。</param>
  /// <param name="worldEnd">世界终点。</param>
  /// <param name="frame">本帧屏幕空间状态。</param>
  /// <param name="thickness">线宽（屏幕像素）。</param>
  /// <returns>填充矩形。</returns>
  public static Rectangle Build(
    Vector2 worldStart,
    Vector2 worldEnd,
    CameraFrameScreenState frame,
    int thickness)
  {
    var a = CameraScreenSpaceWorldMapper.ToScreen(worldStart, frame);
    var b = CameraScreenSpaceWorldMapper.ToScreen(worldEnd, frame);
    return BuildFromScreen(a, b, thickness);
  }

  private static Rectangle BuildFromScreen(Vector2 a, Vector2 b, int thickness)
  {
    int x0 = (int)MathF.Round(a.X);
    int y0 = (int)MathF.Round(a.Y);
    int x1 = (int)MathF.Round(b.X);
    int y1 = (int)MathF.Round(b.Y);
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
