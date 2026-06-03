namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 地形强制可走补丁，用于修正楼梯/桥口空气墙。
/// </summary>
public static class MapForcedWalkablePatchConfig
{
  /// <summary>全部世界像素可走补丁。</summary>
  public static readonly MapForcedWalkablePatchRect[] Patches =
  {
    new(480f, 522f, 1016f, 1048f),
  };
}
