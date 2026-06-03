using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 更新主角行走动画帧。
/// </summary>
public static class NewcomerVillagePlayerAnimator
{
  /// <summary>
  /// 根据移动状态推进动画。
  /// </summary>
  /// <param name="state">主角状态。</param>
  /// <param name="deltaSeconds">帧间隔秒数。</param>
  public static void Update(NewcomerVillagePlayerState state, float deltaSeconds)
  {
    if (!state.IsMoving)
    {
      state.AnimColumn = UserRoleSpriteConfig.IdleColumnIndex;
      state.AnimTimer = 0f;
      return;
    }
    AdvanceWalkFrame(state, deltaSeconds);
  }

  private static void AdvanceWalkFrame(
    NewcomerVillagePlayerState state,
    float deltaSeconds)
  {
    state.AnimTimer += deltaSeconds;
    if (state.AnimTimer < NewcomerVillagePlayerConfig.WalkFrameSeconds)
      return;
    state.AnimTimer = 0f;
    state.AnimColumn = NextWalkColumn(state.AnimColumn);
  }

  private static int NextWalkColumn(int current)
  {
    if (current == 0)
      return UserRoleSpriteConfig.IdleColumnIndex;
    if (current == UserRoleSpriteConfig.IdleColumnIndex)
      return 2;
    return 0;
  }
}
