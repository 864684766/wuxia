using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 场景人物深度排序 Y（脚底世界 Y）。
/// </summary>
public static class NewcomerVillageSceneCharacterDepthSortYResolver
{
  /// <summary>
  /// 解析排序 Y（脚底世界 Y，与主角同一基准，避免错误叠在主角前）。
  /// </summary>
  /// <param name="worldBottomCenter">世界底边中心。</param>
  /// <returns>排序 Y。</returns>
  public static float Resolve(Vector2 worldBottomCenter)
  {
    return worldBottomCenter.Y;
  }
}
