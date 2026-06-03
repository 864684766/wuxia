namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 建筑精灵碰撞采样参数。
/// </summary>
public static class MapBuildingCollisionConfig
{
  /// <summary>不透明 Alpha 下限（0–255）。</summary>
  public const int MinOpaqueAlpha = 96;

  /// <summary>精灵像素采样步长（越大越快、略粗）。</summary>
  public const int SampleStep = 4;
}
