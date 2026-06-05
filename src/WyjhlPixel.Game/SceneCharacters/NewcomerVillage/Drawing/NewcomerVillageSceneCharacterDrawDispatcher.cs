using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 按人物 Id 分发到对应绘制器。
/// </summary>
public static class NewcomerVillageSceneCharacterDrawDispatcher
{
  /// <summary>
  /// 绘制一名场景人物。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="textures">场景人物纹理集。</param>
  /// <param name="placement">摆放条目。</param>
  /// <param name="elapsedSeconds">动画秒数。</param>
  /// <param name="layerDepth">层深度。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    NewcomerVillageSceneCharacterTextures textures,
    SceneCharacterPlacementEntry placement,
    float elapsedSeconds,
    float layerDepth,
    float cameraZoom)
  {
    if (placement.CharacterId == NewcomerVillageSceneCharacterIds.Farmer)
    {
      NewcomerVillageFarmerDrawer.Draw(
        spriteBatch,
        textures.Farmer,
        elapsedSeconds,
        placement.WorldBottomCenter,
        cameraZoom,
        layerDepth);
      return;
    }
    if (placement.CharacterId == NewcomerVillageSceneCharacterIds.WomanFarmer)
    {
      NewcomerVillageWomanFarmerDrawer.Draw(
        spriteBatch,
        textures.WomanFarmer,
        elapsedSeconds,
        placement.WorldBottomCenter,
        cameraZoom,
        layerDepth);
      return;
    }
    if (placement.CharacterId == NewcomerVillageSceneCharacterIds.FishermanS124)
    {
      NewcomerVillageFishermanS124Drawer.Draw(
        spriteBatch,
        textures.FishermanS124,
        elapsedSeconds,
        placement.WorldBottomCenter,
        cameraZoom,
        layerDepth);
      return;
    }
    if (placement.CharacterId == NewcomerVillageSceneCharacterIds.TaoistS100)
    {
      NewcomerVillageTaoistS100Drawer.Draw(
        spriteBatch,
        textures.TaoistS100,
        elapsedSeconds,
        placement.WorldBottomCenter,
        cameraZoom,
        layerDepth);
    }
  }
}
