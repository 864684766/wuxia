using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 按相机缩放将焦点对齐到世界像素网格，减轻平移时画面抖动。
/// </summary>
public static class CameraPositionSnapper
{
  /// <summary>
  /// 将相机焦点吸附到当前缩放下对应的像素步长网格。
  /// </summary>
  /// <param name="position">原始焦点。</param>
  /// <param name="zoom">相机缩放。</param>
  /// <returns>吸附后的焦点。</returns>
  public static Vector2 Snap(Vector2 position, float zoom)
  {
    if (zoom <= 0f)
      return position;
    float step = 1f / zoom;
    float x = MathF.Round(position.X / step) * step;
    float y = MathF.Round(position.Y / step) * step;
    return new Vector2(x, y);
  }
}
