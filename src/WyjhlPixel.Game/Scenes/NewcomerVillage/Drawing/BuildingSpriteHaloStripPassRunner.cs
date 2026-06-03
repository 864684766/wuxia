using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 按配置重复执行建筑描边清除。
/// </summary>
public static class BuildingSpriteHaloStripPassRunner
{
  /// <summary>
  /// 运行多遍 Halo 清除。
  /// </summary>
  /// <param name="pixels">像素数组。</param>
  /// <param name="width">纹理宽。</param>
  /// <param name="height">纹理高。</param>
  public static void Run(Microsoft.Xna.Framework.Color[] pixels, int width, int height)
  {
    int passes = NewcomerVillageBuildingSpriteAlphaKeyConfig.HaloStripPassCount;
    for (int i = 0; i < passes; i++)
      BuildingSpriteEdgeHaloStripper.Strip(pixels, width, height);
  }
}
