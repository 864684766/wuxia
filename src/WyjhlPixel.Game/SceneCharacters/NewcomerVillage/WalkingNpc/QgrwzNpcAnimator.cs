using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 更新乞丐老人行走/待机动画。
/// </summary>
public static class QgrwzNpcAnimator
{
  /// <summary>
  /// 推进动画状态。
  /// </summary>
  public static void Update(QgrwzNpcState state, float deltaSeconds)
  {
    if (!state.IsMoving || state.IsPausedForDialogue)
    {
      state.AnimColumn = QgrwzNpcSpriteConfig.IdleColumnIndex;
      state.AnimTimer = 0f;
      return;
    }
    state.AnimTimer += deltaSeconds;
    state.AnimColumn = QgrwzNpcWalkColumnResolver.Resolve(state.AnimTimer);
  }
}
