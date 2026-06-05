using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 建筑深度排序 Y（装饰水池略提前绘制，避免遮挡同侧人物）。
/// </summary>
public static class BuildingWorldDepthSortYResolver
{
  /// <summary>水池相对脚点提前的排序 Y（世界像素）。</summary>
  private const float PondSortYBias = 32f;

  /// <summary>解析用于深度队列的排序 Y。</summary>
  public static float Resolve(BuildingPlacementEntry placement)
  {
    float y = placement.WorldPosition.Y;
    if (NewcomerVillageBuildingShadowSkipConfig.ShouldSkip(placement.SpriteId))
      return y - PondSortYBias;
    return y;
  }
}
