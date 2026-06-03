using WyjhlPixel.Core.PixelArt;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 根据逻辑视口与地图尺寸计算相机缩放（像素对齐）。
/// </summary>
public static class NewcomerVillageCameraZoomConfig
{
  /// <summary>逻辑视口宽（与 Game1 内部分辨率一致）。</summary>
  public const int ViewportWidth = 640;

  /// <summary>逻辑视口高。</summary>
  public const int ViewportHeight = 360;

  /// <summary>
  /// 计算默认缩放：内部分辨率 640×360 下以 1:1 世界像素绘制，避免非整数缩放模糊。
  /// </summary>
  /// <returns>相机 Zoom（固定 1）。</returns>
  public static float ComputeDefaultZoom()
  {
    return PixelPerfectScaleSnapper.Snap(1f);
  }
}
