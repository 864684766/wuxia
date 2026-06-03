using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 更新主角行走/站立动画。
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
      ResetIdle(state);
    else
      AdvanceWalk(state, deltaSeconds);
  }

  private static void ResetIdle(NewcomerVillagePlayerState state)
  {
    state.AnimColumn = UserRoleSpriteConfig.IdleColumnIndex;
    state.AnimTimer = 0f;
  }

  private static void AdvanceWalk(
    NewcomerVillagePlayerState state,
    float deltaSeconds)
  {
    state.AnimTimer += deltaSeconds;
    state.AnimColumn = NewcomerVillagePlayerWalkColumnResolver.Resolve(state.AnimTimer);
  }
}
