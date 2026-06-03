using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 按自定义格子边长构建物理分析网格。
/// </summary>
public static class MapPhysicsGridBuilder
{
  /// <summary>
  /// 生成网格。
  /// </summary>
  /// <param name="mapTexture">底图纹理。</param>
  /// <param name="cellSize">格子边长（世界像素）。</param>
  /// <returns>网格。</returns>
  public static MapWalkabilityGrid Build(Texture2D mapTexture, int cellSize)
  {
    int cols = mapTexture.Width / cellSize;
    int rows = mapTexture.Height / cellSize;
    return new MapWalkabilityGrid(cols, rows, cellSize);
  }
}
