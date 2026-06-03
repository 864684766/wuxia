namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 全屏对照模式下的显示方式。
/// </summary>
public enum CollisionMapAlignDebugViewMode
{
  /// <summary>底图 + 半透明碰撞 PNG 叠放。</summary>
  Overlay = 0,

  /// <summary>仅村落地图。</summary>
  BaseOnly = 1,

  /// <summary>仅碰撞 PNG（拉伸为底图尺寸）。</summary>
  CollisionOnly = 2,
}
