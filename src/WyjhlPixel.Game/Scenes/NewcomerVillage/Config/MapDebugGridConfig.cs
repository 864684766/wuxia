namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 地图调试区块网格参数（用于编号报告问题位置）。
/// </summary>
public static class MapDebugGridConfig
{
  /// <summary>横向区块数量。</summary>
  public const int SectorCountX = 12;

  /// <summary>纵向区块数量。</summary>
  public const int SectorCountY = 12;

  /// <summary>区块边框颜色 R。</summary>
  public const int BorderColorR = 255;

  /// <summary>区块边框颜色 G。</summary>
  public const int BorderColorG = 220;

  /// <summary>区块边框颜色 B。</summary>
  public const int BorderColorB = 60;

  /// <summary>区块边框 Alpha。</summary>
  public const int BorderColorA = 200;

  /// <summary>区块编号颜色 R。</summary>
  public const int LabelColorR = 255;

  /// <summary>区块编号颜色 G。</summary>
  public const int LabelColorG = 255;

  /// <summary>区块编号颜色 B。</summary>
  public const int LabelColorB = 255;

  /// <summary>区块编号点阵放大倍数（世界层）。</summary>
  public const int WorldLabelScale = 1;

  /// <summary>HUD 点阵放大倍数。</summary>
  public const int HudLabelScale = 2;
}
