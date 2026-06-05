using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using WyjhlPixel.Core;
using WyjhlPixel.Core.Input;
using WyjhlPixel.Core.Scenes;
using WyjhlPixel.Game.Scenes.NewcomerVillage;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

namespace WyjhlPixel.Game;

public class Game1 : PixelGameBase
{
    private const int LogicWidth = 640;
    private const int LogicHeight = 360;
    private const int WindowScale = 2;

    private Texture2D _pixel = null!;
    private Texture2D _buildingShadow = null!;
    private Texture2D _villageBaseMap = null!;
    private Texture2D _villageCollisionMap = null!;
    private Texture2D _buildSprites = null!;
    private Texture2D _userRole = null!;
    private Texture2D _chest = null!;
    private Texture2D _foregroundOverlay = null!;
    private NewcomerVillageSceneCharacterTextures _sceneCharacterTextures;
    private Texture2D _qgrwzTexture = null!;
    private readonly InputState _input = new();
    private readonly SceneStack _scenes = new();

    public Game1() : base(LogicWidth, LogicHeight, WindowScale)
    {
        Window.Title = "Wyjhl Pixel (Game)";
        // 整数倍放大到窗口（非拉伸），与图片查看器最近邻放大一致。
        FillPresentationToWindow = true;
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        _pixel = new Texture2D(GraphicsDevice, 1, 1, false, SurfaceFormat.Color);
        _pixel.SetData(new[] { Color.White });
        _villageBaseMap = Content.Load<Texture2D>(NewcomerVillageContentKeys.BaseMap);
        _buildingShadow = Content.Load<Texture2D>(
            NewcomerVillageContentKeys.BuildingShadow);
        _villageCollisionMap = Content.Load<Texture2D>(
            NewcomerVillageContentKeys.CollisionMap);
        var buildRaw = Content.Load<Texture2D>(NewcomerVillageContentKeys.BuildSprites);
        _buildSprites = BuildingSpriteTextureProcessor.Process(
            buildRaw,
            GraphicsDevice);
        var roleRaw = Content.Load<Texture2D>(NewcomerVillageContentKeys.UserRole);
        _userRole = UserRoleTextureProcessor.Process(roleRaw, GraphicsDevice);
        var chestRaw = Content.Load<Texture2D>(NewcomerVillageContentKeys.Chest);
        _chest = TreasureChestTextureProcessor.Process(chestRaw, GraphicsDevice);
        _foregroundOverlay = ForegroundOverlayTextureBuilder.Build(
            _villageBaseMap,
            _villageCollisionMap,
            GraphicsDevice);
        var farmerRaw = Content.Load<Texture2D>(
            NewcomerVillageSceneCharacterContentKeys.Farmer);
        var farmer = FarmerTextureProcessor.Process(farmerRaw, GraphicsDevice);
        var womanFarmerRaw = Content.Load<Texture2D>(
            NewcomerVillageSceneCharacterContentKeys.WomanFarmer);
        var womanFarmer = WomanFarmerTextureProcessor.Process(
            womanFarmerRaw, GraphicsDevice);
        var fishermanS124Raw = Content.Load<Texture2D>(
            NewcomerVillageSceneCharacterContentKeys.FishermanS124);
        var fishermanS124 = FishermanS124TextureProcessor.Process(
            fishermanS124Raw, GraphicsDevice);
        var taoistS100Raw = Content.Load<Texture2D>(
            NewcomerVillageSceneCharacterContentKeys.TaoistS100);
        var taoistS100 = TaoistS100TextureProcessor.Process(
            taoistS100Raw, GraphicsDevice);
        _sceneCharacterTextures = new NewcomerVillageSceneCharacterTextures(
            farmer, womanFarmer, fishermanS124, taoistS100);
        var qgrwzRaw = Content.Load<Texture2D>(QgrwzNpcContentKeys.Sprite);
        _qgrwzTexture = QgrwzNpcTextureProcessor.Process(
            qgrwzRaw, GraphicsDevice);
        var waterFlowTextures = NewcomerVillageWaterFlowTexturesLoader.Load(Content);

        _scenes.Replace(new NewcomerVillageScene(
            this,
            _input,
            _pixel,
            _buildingShadow,
            _villageBaseMap,
            _villageCollisionMap,
            _buildSprites,
            _userRole,
            _chest,
            _foregroundOverlay,
            waterFlowTextures,
            _sceneCharacterTextures,
            _qgrwzTexture));
    }

    protected override void Update(GameTime gameTime)
    {
        _input.Update();

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed
            || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        _scenes.Current?.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void DrawScene(GameTime gameTime)
    {
        var scene = _scenes.Current;
        if (scene is null) return;

        scene.DrawWorld(gameTime, SpriteBatch);
        scene.DrawUi(gameTime, SpriteBatch);
    }
}
