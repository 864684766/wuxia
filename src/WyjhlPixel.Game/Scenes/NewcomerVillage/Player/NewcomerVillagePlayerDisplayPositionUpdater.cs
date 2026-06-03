using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 每帧根据物理坐标更新主角显示坐标。
/// </summary>
public static class NewcomerVillagePlayerDisplayPositionUpdater
{
  /// <summary>
  /// 刷新显示坐标（与相机吸附步长一致）。
  /// </summary>
  /// <param name="state">主角状态。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  public static void Update(NewcomerVillagePlayerState state, float cameraZoom)
  {
    state.DisplayPosition = PlayerDisplayPositionSnapper.Snap(
      state.Position, cameraZoom);
  }
}
