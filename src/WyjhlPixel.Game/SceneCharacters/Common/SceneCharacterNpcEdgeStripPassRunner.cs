using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 按 NPC 配置重复执行光晕与浅灰边缘清除。
/// </summary>
public static class SceneCharacterNpcEdgeStripPassRunner
{
  /// <summary>
  /// 近白/浅灰光晕多遍剥离。
  /// </summary>
  public static void RunHaloStrip(Microsoft.Xna.Framework.Color[] pixels, int width, int height)
  {
    int passes = SceneCharacterNpcSpriteAlphaKeyConfig.HaloStripPassCount;
    for (int i = 0; i < passes; i++)
    {
      UserRoleEdgeHaloStripper.Strip(
        pixels,
        width,
        height,
        SceneCharacterNpcSpriteAlphaKeyConfig.HaloStripMinChannel,
        SceneCharacterNpcSpriteAlphaKeyConfig.HaloMaxSaturation);
    }
  }

  /// <summary>
  /// 浅灰度抗锯齿边缘清除。
  /// </summary>
  public static void RunChromaStrip(Microsoft.Xna.Framework.Color[] pixels, int width, int height)
  {
    int passes = SceneCharacterNpcSpriteAlphaKeyConfig.ChromaStripPassCount;
    for (int i = 0; i < passes; i++)
    {
      SceneCharacterNpcEdgeChromaStripper.Strip(
        pixels,
        width,
        height,
        SceneCharacterNpcSpriteAlphaKeyConfig.ChromaEdgeMinChannel,
        SceneCharacterNpcSpriteAlphaKeyConfig.ChromaEdgeMaxSaturation);
    }
  }

  /// <summary>
  /// 深灰中性边缘清除（仅极低饱和，避免误伤草帽/肤色）。
  /// </summary>
  public static void RunNeutralGrayStrip(
    Microsoft.Xna.Framework.Color[] pixels,
    int width,
    int height)
  {
    int passes = SceneCharacterNpcSpriteAlphaKeyConfig.NeutralGrayStripPassCount;
    for (int i = 0; i < passes; i++)
    {
      SceneCharacterNpcEdgeChromaStripper.Strip(
        pixels,
        width,
        height,
        SceneCharacterNpcSpriteAlphaKeyConfig.NeutralGrayEdgeMinChannel,
        SceneCharacterNpcSpriteAlphaKeyConfig.NeutralGrayEdgeMaxSaturation);
    }
  }
}
