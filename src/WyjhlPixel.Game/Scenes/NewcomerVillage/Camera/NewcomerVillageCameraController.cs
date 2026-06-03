using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Core.Input;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Camera;

/// <summary>
/// 预览阶段键盘平移镜头，并在每帧吸附像素网格。
/// </summary>
public sealed class NewcomerVillageCameraController
{
  private readonly Camera2D _camera;
  private readonly InputState _input;

  /// <summary>创建相机控制器。</summary>
  public NewcomerVillageCameraController(Camera2D camera, InputState input)
  {
    _camera = camera;
    _input = input;
  }

  /// <summary>根据输入更新相机并吸附。</summary>
  public void Update(GameTime gameTime)
  {
    ApplyPanInput(gameTime);
    _camera.ApplySnapAndBounds();
  }

  private void ApplyPanInput(GameTime gameTime)
  {
    var dir = NewcomerVillageCameraInput.ReadPanDirection(_input);
    if (dir == Vector2.Zero)
      return;
    float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
    _camera.Position += dir * NewcomerVillageMapConfig.PreviewPanSpeed * dt;
    _camera.ClampToMap();
  }

}
