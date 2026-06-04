using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 按深度队列绘制阴影、建筑与主角。
/// </summary>
public static class WorldDepthSortedDrawer
{
  /// <summary>
  /// 按队列顺序绘制实体。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="buildingShadow">建筑阴影透明 PNG。</param>
  /// <param name="entries">绘制队列。</param>
  /// <param name="placements">建筑摆放。</param>
  /// <param name="chests">宝箱摆放。</param>
  /// <param name="buildSprites">建筑纹理。</param>
  /// <param name="chestTexture">宝箱纹理。</param>
  /// <param name="userRole">主角纹理。</param>
  /// <param name="playerState">主角状态。</param>
  /// <param name="sceneCharacters">场景人物摆放。</param>
  /// <param name="sceneCharacterTextures">场景人物纹理集。</param>
  /// <param name="sceneCharacterElapsed">各人物动画秒数。</param>
  /// <param name="walkingNpcTexture">行走 NPC 纹理（可选）。</param>
  /// <param name="walkingNpcState">行走 NPC 状态（可选）。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D buildingShadow,
    WorldDepthDrawEntry[] entries,
    BuildingPlacementEntry[] placements,
    TreasureChestEntry[] chests,
    Texture2D buildSprites,
    Texture2D chestTexture,
    Texture2D userRole,
    NewcomerVillagePlayerState playerState,
    SceneCharacterPlacementEntry[] sceneCharacters,
    NewcomerVillageSceneCharacterTextures sceneCharacterTextures,
    float[] sceneCharacterElapsed,
    Texture2D? walkingNpcTexture,
    QgrwzNpcState? walkingNpcState,
    float cameraZoom)
  {
    foreach (var entry in entries)
    {
      DrawOneEntry(spriteBatch, buildingShadow, entry, placements, chests,
        buildSprites, chestTexture, userRole, playerState,
        sceneCharacters, sceneCharacterTextures, sceneCharacterElapsed,
        walkingNpcTexture, walkingNpcState, cameraZoom);
    }
  }

  private static void DrawOneEntry(
    SpriteBatch spriteBatch,
    Texture2D buildingShadow,
    WorldDepthDrawEntry entry,
    BuildingPlacementEntry[] placements,
    TreasureChestEntry[] chests,
    Texture2D buildSprites,
    Texture2D chestTexture,
    Texture2D userRole,
    NewcomerVillagePlayerState playerState,
    SceneCharacterPlacementEntry[] sceneCharacters,
    NewcomerVillageSceneCharacterTextures sceneCharacterTextures,
    float[] sceneCharacterElapsed,
    Texture2D? walkingNpcTexture,
    QgrwzNpcState? walkingNpcState,
    float cameraZoom)
  {
    if (entry.Kind == WorldDepthDrawKind.Player)
      DrawPlayer(spriteBatch, userRole, playerState, entry, cameraZoom);
    else if (entry.Kind == WorldDepthDrawKind.SceneCharacter)
      DrawSceneCharacter(spriteBatch, sceneCharacterTextures, sceneCharacters,
        sceneCharacterElapsed, entry, cameraZoom);
    else if (entry.Kind == WorldDepthDrawKind.WalkingNpc)
      DrawWalkingNpc(spriteBatch, walkingNpcTexture, walkingNpcState, entry, cameraZoom);
    else if (entry.Kind == WorldDepthDrawKind.Chest)
      DrawChest(spriteBatch, chestTexture, chests, entry);
    else if (entry.Kind == WorldDepthDrawKind.BuildingShadow)
      DrawBuildingShadow(spriteBatch, buildSprites, buildingShadow, placements, entry);
    else
      DrawBuilding(spriteBatch, buildSprites, placements, entry);
  }

  private static void DrawSceneCharacter(
    SpriteBatch spriteBatch,
    NewcomerVillageSceneCharacterTextures textures,
    SceneCharacterPlacementEntry[] placements,
    float[] elapsedByIndex,
    WorldDepthDrawEntry entry,
    float cameraZoom)
  {
    WorldDepthSortedDrawerSceneCharacter.Draw(
      spriteBatch, textures, placements, elapsedByIndex, entry, cameraZoom);
  }

  private static void DrawBuildingShadow(
    SpriteBatch spriteBatch,
    Texture2D buildSprites,
    Texture2D buildingShadow,
    BuildingPlacementEntry[] placements,
    WorldDepthDrawEntry entry)
  {
    var placement = placements[entry.ItemIndex];
    BuildingShadowDrawer.Draw(
      spriteBatch, buildSprites, buildingShadow, placement, entry.LayerDepth);
  }

  private static void DrawBuilding(
    SpriteBatch spriteBatch,
    Texture2D buildSprites,
    BuildingPlacementEntry[] placements,
    WorldDepthDrawEntry entry)
  {
    var placement = placements[entry.ItemIndex];
    var source = NewcomerVillageBuildingSpriteConfig.GetSourceRect(placement.SpriteId);
    float scale = NewcomerVillageBuildingScaleConfig.WorldScale;
    SpriteDrawHelper.DrawBottomCenter(
      spriteBatch, buildSprites, source, placement.WorldPosition,
      scale, entry.LayerDepth);
  }

  private static void DrawChest(
    SpriteBatch spriteBatch,
    Texture2D chestTexture,
    TreasureChestEntry[] chests,
    WorldDepthDrawEntry entry)
  {
    var chest = chests[entry.ItemIndex];
    TreasureChestDrawer.Draw(spriteBatch, chestTexture, chest, entry.LayerDepth);
  }

  private static void DrawPlayer(
    SpriteBatch spriteBatch,
    Texture2D userRole,
    NewcomerVillagePlayerState playerState,
    WorldDepthDrawEntry entry,
    float cameraZoom)
  {
    UserRoleDrawer.DrawWithDepth(
      spriteBatch, userRole, playerState, entry.LayerDepth, cameraZoom);
  }

  private static void DrawWalkingNpc(
    SpriteBatch spriteBatch,
    Texture2D? texture,
    QgrwzNpcState? state,
    WorldDepthDrawEntry entry,
    float cameraZoom)
  {
    if (texture is null || state is null)
      return;
    QgrwzNpcDrawer.Draw(
      spriteBatch, texture, state, cameraZoom, entry.LayerDepth);
  }
}
