using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Animation;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 绘制新手村底图、建筑与主角（世界坐标 + 统一相机矩阵）。
/// </summary>
public sealed class NewcomerVillageWorldDrawer
{
  private readonly BuildingPlacementEntry[] _sortedPlacements;

  /// <summary>创建世界绘制器。</summary>
  public NewcomerVillageWorldDrawer()
  {
    _sortedPlacements = BuildingDrawSorter.SortByDepth(
      NewcomerVillageBuildingPlacements.Preview);
  }

  /// <summary>在世界原点绘制底图。</summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="baseMap">底图纹理。</param>
  public void DrawBaseMap(SpriteBatch spriteBatch, Texture2D baseMap)
  {
    spriteBatch.Draw(baseMap, Vector2.Zero, Color.White);
  }

  /// <summary>按深度绘制建筑与主角。</summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="buildSprites">建筑纹理。</param>
  /// <param name="chest">宝箱纹理。</param>
  /// <param name="userRole">主角纹理。</param>
  /// <param name="buildingShadow">建筑阴影透明 PNG。</param>
  /// <param name="playerState">主角状态。</param>
  /// <param name="sceneCharacterTextures">场景人物纹理集。</param>
  /// <param name="sceneCharacterAnim">场景人物动画缓冲。</param>
  /// <param name="walkingNpcTexture">行走 NPC 纹理。</param>
  /// <param name="walkingNpcState">行走 NPC 状态。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  public void DrawSortedEntities(
    SpriteBatch spriteBatch,
    Texture2D buildingShadow,
    Texture2D buildSprites,
    Texture2D chest,
    Texture2D userRole,
    NewcomerVillageSceneCharacterTextures sceneCharacterTextures,
    NewcomerVillagePlayerState playerState,
    NewcomerVillageSceneCharacterAnimStateBuffer sceneCharacterAnim,
    Texture2D walkingNpcTexture,
    QgrwzNpcState walkingNpcState,
    float cameraZoom)
  {
    var sceneChars = NewcomerVillageSceneCharacterPlacements.All;
    var elapsed = NewcomerVillageSceneCharacterElapsedSecondsExtractor.Extract(
      sceneCharacterAnim);
    var entries = WorldDepthDrawQueueBuilder.Build(
      _sortedPlacements,
      TreasureChestPlacementConfig.Chests,
      playerState,
      sceneChars,
      walkingNpcState);
    WorldDepthSortedDrawer.Draw(
      spriteBatch,
      buildingShadow,
      entries,
      _sortedPlacements,
      TreasureChestPlacementConfig.Chests,
      buildSprites,
      chest,
      userRole,
      playerState,
      sceneChars,
      sceneCharacterTextures,
      elapsed,
      walkingNpcTexture,
      walkingNpcState,
      cameraZoom);
  }
}
