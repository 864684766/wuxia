using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 阴影 layerDepth 略小于建筑，保证阴影先画、建筑后画盖住重叠区。
/// </summary>
public static class BuildingShadowLayerDepthResolver
{
  /// <summary>
  /// 由建筑 layerDepth 解析阴影深度（更靠后）。
  /// </summary>
  /// <param name="buildingLayerDepth">建筑深度。</param>
  /// <returns>阴影深度。</returns>
  public static float Resolve(float buildingLayerDepth)
  {
    float depth = buildingLayerDepth
      - NewcomerVillageBuildingShadowConfig.LayerDepthBehindBias;
    return System.MathF.Max(WorldDepthLayerMapper.MinDepth, depth);
  }
}
