using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 新手村地图与相机默认参数（与底图 PNG 像素尺寸一致）。
/// </summary>
public static class NewcomerVillageMapConfig
{
  /// <summary>设计目标边长（若后续换 2024 图可只改 PNG 与本值）。</summary>
  public const int DesignMapSize = 2024;

  /// <summary>当前底图宽度（像素）。</summary>
  public const int MapWidth = 1254;

  /// <summary>当前底图高度（像素）。</summary>
  public const int MapHeight = 1254;

  /// <summary>默认镜头缩放（由 <see cref="NewcomerVillageCameraZoomConfig"/> 按「可见 1/3 村子」计算）。</summary>
  public static readonly float DefaultZoom = NewcomerVillageCameraZoomConfig.ComputeDefaultZoom();

  /// <summary>预览时相机初始焦点（村道十字路口附近）。</summary>
  public static readonly Vector2 DefaultCameraPosition = new(627f, 580f);

  /// <summary>预览平移镜头速度（世界像素/秒，略降以减轻晃动感）。</summary>
  public const float PreviewPanSpeed = 120f;
}
