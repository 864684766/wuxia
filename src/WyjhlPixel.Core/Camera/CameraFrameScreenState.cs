using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 单帧相机屏幕空间参数（原点与绘制缩放，供底图与精灵共用）。
/// </summary>
/// <param name="Origin">世界 (0,0) 对应的屏幕左上角（已取整）。</param>
/// <param name="DrawZoom">像素对齐后的绘制缩放。</param>
/// <param name="SnappedCamera">吸附后的相机焦点。</param>
public readonly record struct CameraFrameScreenState(
  Vector2 Origin,
  float DrawZoom,
  Vector2 SnappedCamera);
