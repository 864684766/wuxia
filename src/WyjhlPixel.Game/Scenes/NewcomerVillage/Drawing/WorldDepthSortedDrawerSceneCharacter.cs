using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 绘制深度队列中的场景人物项。
/// </summary>
internal static class WorldDepthSortedDrawerSceneCharacter
{
  /// <summary>
  /// 绘制一名场景人物。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="textures">场景人物纹理集。</param>
  /// <param name="placements">摆放列表。</param>
  /// <param name="elapsedByIndex">各人物动画秒数。</param>
  /// <param name="entry">队列项。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  internal static void Draw(
    SpriteBatch spriteBatch,
    NewcomerVillageSceneCharacterTextures textures,
    SceneCharacterPlacementEntry[] placements,
    float[] elapsedByIndex,
    WorldDepthDrawEntry entry,
    float cameraZoom)
  {
    var placement = placements[entry.ItemIndex];
    float elapsed = elapsedByIndex[entry.ItemIndex];
    NewcomerVillageSceneCharacterDrawDispatcher.Draw(
      spriteBatch, textures, placement, elapsed, entry.LayerDepth, cameraZoom);
  }
}
