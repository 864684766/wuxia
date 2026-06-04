using WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 同步绘制用脚底吸附坐标。
/// </summary>
public static class QgrwzNpcDisplayPositionUpdater
{
  /// <summary>
  /// 更新 DisplayPosition。
  /// </summary>
  public static void Update(QgrwzNpcState state, float cameraZoom)
  {
    state.DisplayPosition = PlayerDisplayPositionSnapper.Snap(
      state.Position, cameraZoom);
  }
}
