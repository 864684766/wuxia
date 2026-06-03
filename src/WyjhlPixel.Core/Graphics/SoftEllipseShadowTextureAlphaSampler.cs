using System;

namespace WyjhlPixel.Core.Graphics;

/// <summary>
/// 按椭圆距离采样软阴影 Alpha。
/// </summary>
public static class SoftEllipseShadowTextureAlphaSampler
{
  /// <summary>
  /// 计算单像素 Alpha。
  /// </summary>
  /// <param name="x">像素 X。</param>
  /// <param name="y">像素 Y。</param>
  /// <param name="width">贴图宽。</param>
  /// <param name="height">贴图高。</param>
  /// <returns>Alpha 0–255。</returns>
  public static byte Sample(int x, int y, int width, int height)
  {
    float distSq = ComputeNormalizedDistanceSquared(x, y, width, height);
    if (distSq >= 1f)
      return 0;
    float t = 1f - distSq;
    float a = MathF.Pow(t, SoftEllipseShadowTextureConfig.EdgeFalloffPower);
    return (byte)(a * SoftEllipseShadowTextureConfig.MaxAlpha);
  }

  private static float ComputeNormalizedDistanceSquared(
    int x,
    int y,
    int width,
    int height)
  {
    float nx = (x + 0.5f - width * 0.5f) / (width * 0.5f);
    float ny = (y + 0.5f - height * 0.5f) / (height * 0.5f);
    return nx * nx + ny * ny;
  }
}
