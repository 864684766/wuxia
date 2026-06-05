using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 场景人物深度排序 Y（脚底世界 Y）。
/// </summary>
public static class NewcomerVillageSceneCharacterDepthSortYResolver
{
  /// <summary>人物相对脚点略延后绘制，避免被建筑贴图盖住。</summary>
  private const float DrawInFrontBias = 18f;

  /// <summary>
  /// 解析排序 Y。
  /// </summary>
  /// <param name="worldBottomCenter">世界底边中心。</param>
  /// <returns>排序 Y。</returns>
  public static float Resolve(Vector2 worldBottomCenter)
  {
    return worldBottomCenter.Y + DrawInFrontBias;
  }
}
