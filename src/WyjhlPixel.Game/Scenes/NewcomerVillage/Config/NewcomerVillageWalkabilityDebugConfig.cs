namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 行走区域调试显示开关与颜色配置。
/// </summary>
public static class NewcomerVillageWalkabilityDebugConfig
{
  /// <summary>进入场景时默认显示行走 overlay（与 PNG 叠图对照无关）。</summary>
  public const bool ShowOverlayOnStart = false;

  /// <summary>默认 overlay 显示方式。</summary>
  public const WalkabilityDebugDisplayMode DisplayMode =
    WalkabilityDebugDisplayMode.TerrainTint;

  /// <summary>碰撞底图阻挡区半透明色（RGBA）。</summary>
  public static readonly Microsoft.Xna.Framework.Color TerrainBlockedTint =
    new(170, 170, 185, 120);

  /// <summary>建筑地形半透明色（RGBA）。</summary>
  public static readonly Microsoft.Xna.Framework.Color BuildingTerrainTint =
    new(210, 140, 60, 130);

  /// <summary>不可行走格子半透明色（RGBA）。</summary>
  public static readonly Microsoft.Xna.Framework.Color BlockedTileTint =
    new(255, 70, 90, 110);

  /// <summary>可行走格子半透明色（RGBA）。</summary>
  public static readonly Microsoft.Xna.Framework.Color WalkableTileTint =
    new(80, 255, 120, 45);

  /// <summary>线段模式：可行走侧边界线颜色（RGBA）。</summary>
  public static readonly Microsoft.Xna.Framework.Color WalkableBorderColor =
    new(80, 255, 120, 220);

  /// <summary>线段模式：不可行走侧边界线颜色（RGBA）。</summary>
  public static readonly Microsoft.Xna.Framework.Color BlockedBorderColor =
    new(255, 70, 90, 235);

  /// <summary>边界线段模式线宽（世界像素，经缩放后绘制）。</summary>
  public const int DebugLineWidth = 2;
}
