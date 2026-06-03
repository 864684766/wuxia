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
  /// <param name="farmerTexture">农夫纹理。</param>
  /// <param name="placement">摆放条目。</param>
  /// <param name="elapsedSeconds">动画秒数。</param>
  /// <param name="layerDepth">层深度。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D farmerTexture,
    SceneCharacterPlacementEntry placement,
    float elapsedSeconds,
    float layerDepth,
    float cameraZoom)
  {
    if (placement.CharacterId == NewcomerVillageSceneCharacterIds.Farmer)
      DrawFarmer(spriteBatch, farmerTexture, placement, elapsedSeconds, layerDepth, cameraZoom);
  }

  private static void DrawFarmer(
    SpriteBatch spriteBatch,
    Texture2D farmerTexture,
    SceneCharacterPlacementEntry placement,
    float elapsedSeconds,
    float layerDepth,
    float cameraZoom)
  {
    NewcomerVillageFarmerDrawer.Draw(
      spriteBatch,
      farmerTexture,
      elapsedSeconds,
      placement.WorldBottomCenter,
      cameraZoom,
      layerDepth);
  }
}
