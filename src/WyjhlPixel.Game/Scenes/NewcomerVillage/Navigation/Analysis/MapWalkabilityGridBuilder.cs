using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 由地图纹理尺寸构建行走分析网格。
/// </summary>
public static class MapWalkabilityGridBuilder
{
  /// <summary>
  /// 按底图或碰撞图尺寸生成网格。
  /// </summary>
  /// <param name="mapTexture">与底图同尺寸的纹理。</param>
  /// <returns>网格尺寸。</returns>
  public static MapWalkabilityGrid Build(Texture2D mapTexture)
  {
    int tileSize = MapAnalysisConfig.TileSize;
    int cols = mapTexture.Width / tileSize;
    int rows = mapTexture.Height / tileSize;
    return new MapWalkabilityGrid(cols, rows, tileSize);
  }
}
