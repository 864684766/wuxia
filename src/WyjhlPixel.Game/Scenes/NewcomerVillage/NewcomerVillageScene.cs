using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Core.Input;
using WyjhlPixel.Core.Scenes;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Camera;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Player;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Animation;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Dialogue;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage;

/// <summary>
/// 新手村场景：大地图、建筑、主角、行走调试 overlay。
/// </summary>
public sealed class NewcomerVillageScene : IScene
{
  private readonly PixelGameBase _game;
  private readonly InputState _input;
  private readonly Texture2D _pixel;
  private readonly Texture2D _buildingShadow;
  private readonly Texture2D _baseMap;
  private readonly Texture2D _collisionMap;
  private readonly Texture2D _buildSprites;
  private readonly Texture2D _userRole;
  private readonly Texture2D _chest;
  private readonly Texture2D _foregroundOverlay;
  private readonly NewcomerVillageWaterFlowTextures _waterFlowTextures;
  private readonly NewcomerVillageSceneCharacterTextures _sceneCharacterTextures;
  private readonly Texture2D _qgrwzTexture;
  private readonly Camera2D _camera = new();
  private readonly NewcomerVillageWorldDrawer _worldDrawer = new();
  private readonly NewcomerVillageWaterFlowAnimator _waterFlowAnimator = new();
  private readonly NewcomerVillageSceneCharacterAnimStateBuffer _sceneCharacterAnim = new();
  private readonly QgrwzNpcController _qgrwzNpc = new();
  private NewcomerVillagePlayerController _playerController = null!;
  private NewcomerVillageWalkabilityOverlay _walkOverlay = null!;
  private MapAnalyzedWalkabilityAnalysisResult _walkAnalysis = null!;
  private MapPhysicsCollisionWorld _physicsWorld = null!;
  private bool _showWalkOverlay;
  private bool _showDebugGrid;
  private bool _collisionAlignDebug;
  private bool _showCollisionPngOverlay;
  private CollisionMapAlignDebugViewMode _alignViewMode =
    CollisionMapAlignDebugViewMode.Overlay;

  /// <summary>创建新手村场景。</summary>
  public NewcomerVillageScene(
    PixelGameBase game,
    InputState input,
    Texture2D pixel,
    Texture2D buildingShadow,
    Texture2D baseMap,
    Texture2D collisionMap,
    Texture2D buildSprites,
    Texture2D userRole,
    Texture2D chest,
    Texture2D foregroundOverlay,
    NewcomerVillageWaterFlowTextures waterFlowTextures,
    NewcomerVillageSceneCharacterTextures sceneCharacterTextures,
    Texture2D qgrwzTexture)
  {
    _game = game;
    _input = input;
    _pixel = pixel;
    _buildingShadow = buildingShadow;
    _baseMap = baseMap;
    _collisionMap = collisionMap;
    _buildSprites = buildSprites;
    _userRole = userRole;
    _chest = chest;
    _foregroundOverlay = foregroundOverlay;
    _waterFlowTextures = waterFlowTextures;
    _sceneCharacterTextures = sceneCharacterTextures;
    _qgrwzTexture = qgrwzTexture;
  }

  /// <inheritdoc />
  public void OnEnter()
  {
    InitCamera();
    InitWalkability();
    BuildingSpriteOpaqueBottomRowCache.Build(_buildSprites);
    InitPlayer();
    _qgrwzNpc.Reset();
    _collisionAlignDebug = NewcomerVillageCollisionAlignDebugConfig.EnableOnStart;
    ApplyCollisionAlignPresentation();
  }

  /// <inheritdoc />
  public void OnExit()
  {
    _game.StretchPresentationToWindow = false;
  }

  /// <inheritdoc />
  public void Update(GameTime gameTime)
  {
    UpdateDebugToggles();
    if (_collisionAlignDebug)
      return;
    UpdateSceneCharacters(gameTime);
    _waterFlowAnimator.Advance((float)gameTime.ElapsedGameTime.TotalSeconds);
    UpdateWalkingNpc(gameTime);
    _playerController.MovementEnabled = !_qgrwzNpc.IsDialogueActive;
    _playerController.WalkingNpcBlockFeet = _qgrwzNpc.State.Position;
    _playerController.Update(gameTime);
  }

  private void UpdateWalkingNpc(GameTime gameTime)
  {
    _qgrwzNpc.Update(
      gameTime,
      _physicsWorld,
      _playerController.State.Position,
      _input,
      _camera.Zoom);
  }

  private void UpdateSceneCharacters(GameTime gameTime)
  {
    float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
    NewcomerVillageSceneCharacterAnimUpdater.Update(_sceneCharacterAnim, dt);
  }

  /// <inheritdoc />
  public void DrawWorld(GameTime gameTime, SpriteBatch spriteBatch)
  {
    if (_collisionAlignDebug)
    {
      var gfx = _game.GfxStates;
      spriteBatch.Begin(SpriteSortMode.Deferred, gfx.AlphaBlend, gfx.PointClamp);
      DrawCollisionAlignWorld(spriteBatch);
      spriteBatch.End();
      return;
    }
    var matrix = BuildWorldRenderMatrix();
    var gfxStates = _game.GfxStates;
    int waterFrame = _waterFlowAnimator.FrameIndex;
    spriteBatch.Begin(
      SpriteSortMode.Deferred,
      gfxStates.AlphaBlend,
      gfxStates.PointClamp,
      null,
      null,
      null,
      matrix);
    DrawWorldTerrainLayer(spriteBatch);
    spriteBatch.End();

    spriteBatch.Begin(
      SpriteSortMode.Deferred,
      gfxStates.Additive,
      gfxStates.PointClamp,
      null,
      null,
      null,
      matrix);
    NewcomerVillageWaterFlowDrawer.DrawHighlight(
      spriteBatch, _waterFlowTextures, waterFrame);
    spriteBatch.End();

    spriteBatch.Begin(
      SpriteSortMode.Deferred,
      gfxStates.AlphaBlend,
      gfxStates.PointClamp,
      null,
      null,
      null,
      matrix);
    DrawWorldEntityLayer(spriteBatch);
    spriteBatch.End();
  }

  private Matrix BuildWorldRenderMatrix()
  {
    return CameraWorldRenderMatrixBuilder.Build(
      _camera.Position,
      _camera.Zoom,
      _game.InternalWidth,
      _game.InternalHeight);
  }

  /// <inheritdoc />
  public void DrawUi(GameTime gameTime, SpriteBatch spriteBatch)
  {
    if (_collisionAlignDebug)
    {
      DrawCollisionAlignUi(spriteBatch);
      return;
    }
    var gfx = _game.GfxStates;
    spriteBatch.Begin(SpriteSortMode.Deferred, gfx.AlphaBlend, gfx.PointClamp);
    if (_showWalkOverlay)
    {
      WalkabilityDebugLegendDrawer.Draw(spriteBatch, _pixel, _game.InternalWidth);
      WalkabilityDebugLocationHudDrawer.Draw(
        spriteBatch,
        _pixel,
        _playerController.State.Position);
    }
    if (_qgrwzNpc.IsDialogueActive)
    {
      QgrwzNpcDialogueUiDrawer.Draw(
        spriteBatch,
        _pixel,
        _game.InternalWidth,
        _game.InternalHeight,
        _qgrwzNpc.Dialogue.Session);
    }
    spriteBatch.End();
  }

  private void InitCamera()
  {
    _camera.SetViewport(_game.InternalWidth, _game.InternalHeight);
    _camera.MapWidth = _baseMap.Width;
    _camera.MapHeight = _baseMap.Height;
    _camera.Zoom = NewcomerVillageMapConfig.DefaultZoom;
    _camera.Follow(NewcomerVillagePlayerConfig.SpawnPosition);
  }

  private void InitWalkability()
  {
    _walkAnalysis = MapAnalyzedWalkabilityAnalysisBuilder.Build(
      _baseMap, _collisionMap, _buildSprites, _chest);
    _physicsWorld = MapPhysicsCollisionWorldBuilder.Build(
      _baseMap, _collisionMap, _buildSprites, _chest);
    var segments = MapAnalyzedWalkabilityBoundaryBuilder.BuildFromMask(
      _walkAnalysis.Mask);
    _walkOverlay = new NewcomerVillageWalkabilityOverlay(_walkAnalysis, segments);
    _showWalkOverlay = NewcomerVillageWalkabilityDebugConfig.ShowOverlayOnStart;
  }

  private void InitPlayer()
  {
    _playerController = new NewcomerVillagePlayerController(
      _camera, _input, _physicsWorld);
  }

  private void UpdateDebugToggles()
  {
    UpdateCollisionAlignDebugToggle();
    UpdateAlignViewModeToggle();
    UpdateCollisionPngOverlayToggle();
    UpdateWalkabilityDebugToggles();
  }

  private void UpdateCollisionAlignDebugToggle()
  {
    if (!CollisionMapAlignDebugToggleInput.WasTogglePressed(_input))
      return;
    ToggleCollisionAlignDebug();
  }

  private void UpdateAlignViewModeToggle()
  {
    if (!_collisionAlignDebug)
      return;
    if (CollisionMapAlignDebugViewModeInput.TryReadMode(_input, out var mode))
      _alignViewMode = mode;
  }

  private void UpdateCollisionPngOverlayToggle()
  {
    if (_collisionAlignDebug)
      return;
    if (CollisionMapWorldOverlayToggleInput.WasTogglePressed(_input))
      _showCollisionPngOverlay = !_showCollisionPngOverlay;
  }

  private void UpdateWalkabilityDebugToggles()
  {
    if (WalkabilityOverlayToggleInput.WasTogglePressed(_input))
      _showWalkOverlay = !_showWalkOverlay;
    if (WalkabilityDebugGridToggleInput.WasTogglePressed(_input))
      _showDebugGrid = !_showDebugGrid;
  }

  private void ToggleCollisionAlignDebug()
  {
    _collisionAlignDebug = !_collisionAlignDebug;
    ApplyCollisionAlignPresentation();
    if (!_collisionAlignDebug)
      RestoreGameplayCamera();
  }

  private void ApplyCollisionAlignPresentation()
  {
    _game.StretchPresentationToWindow = _collisionAlignDebug;
    if (!_collisionAlignDebug)
      return;
    CollisionMapAlignDebugCameraFitter.ApplyFit(
      _camera,
      _game.InternalWidth,
      _game.InternalHeight,
      _baseMap.Width,
      _baseMap.Height);
  }

  private void RestoreGameplayCamera()
  {
    _camera.Zoom = NewcomerVillageMapConfig.DefaultZoom;
    _camera.Follow(_playerController.State.DisplayPosition);
  }

  private void DrawWorldTerrainLayer(SpriteBatch spriteBatch)
  {
    _worldDrawer.DrawBaseMap(spriteBatch, _baseMap);
    NewcomerVillageWaterFlowDrawer.Draw(
      spriteBatch, _waterFlowTextures, _waterFlowAnimator.FrameIndex);
    DrawCollisionPngOverlayIfEnabled(spriteBatch);
  }

  private void DrawWorldEntityLayer(SpriteBatch spriteBatch)
  {
    _worldDrawer.DrawSortedEntities(
      spriteBatch,
      _buildingShadow,
      _buildSprites,
      _chest,
      _userRole,
      _sceneCharacterTextures,
      _playerController.State,
      _sceneCharacterAnim,
      _qgrwzTexture,
      _qgrwzNpc.State,
      _camera.Zoom);
    ForegroundOverlayDrawer.Draw(spriteBatch, _foregroundOverlay);
    DrawWalkabilityOverlayIfEnabled(spriteBatch);
    DrawDebugGridIfEnabled(spriteBatch);
  }

  private void DrawWalkabilityOverlayIfEnabled(SpriteBatch spriteBatch)
  {
    if (!_showWalkOverlay)
      return;
    _walkOverlay.Draw(
      spriteBatch, _pixel, _camera.Position, _camera.Zoom);
  }

  private void DrawDebugGridIfEnabled(SpriteBatch spriteBatch)
  {
    if (!_showDebugGrid)
      return;
    MapDebugSectorGridDrawer.Draw(
      spriteBatch, _pixel, _camera.Position, _camera.Zoom);
  }

  private void DrawCollisionAlignUi(SpriteBatch spriteBatch)
  {
    if (!NewcomerVillageCollisionAlignDebugConfig.ShowAlignChrome)
      return;
    var gfx = _game.GfxStates;
    spriteBatch.Begin(SpriteSortMode.Deferred, gfx.AlphaBlend, gfx.PointClamp);
    CollisionMapAlignDebugSceneUiDrawer.Draw(
      spriteBatch,
      _pixel,
      _game.InternalWidth,
      _game.InternalHeight,
      _baseMap,
      _collisionMap,
      _alignViewMode);
    spriteBatch.End();
  }

  private void DrawCollisionAlignWorld(SpriteBatch spriteBatch)
  {
    CollisionMapAlignDebugCameraFitter.ApplyFit(
      _camera,
      _game.InternalWidth,
      _game.InternalHeight,
      _baseMap.Width,
      _baseMap.Height);
    CollisionMapAlignDebugTextureDrawer.Draw(
      spriteBatch,
      _baseMap,
      _collisionMap,
      _camera.Position,
      _camera.Zoom,
      _game.InternalWidth,
      _game.InternalHeight,
      _alignViewMode);
  }

  private void DrawCollisionPngOverlayIfEnabled(SpriteBatch spriteBatch)
  {
    if (!_showCollisionPngOverlay)
      return;
    CollisionMapWorldOverlayDrawer.Draw(spriteBatch, _collisionMap);
  }

}
