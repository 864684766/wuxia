using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 钓翁甩竿：硬切单帧、抛出后长停顿。
/// </summary>
public static class NewcomerVillageFishermanS124CastAnimationConfig
{
  /// <summary>挥竿各步（秒）。</summary>
  public const float ActionStepSeconds = 0.4f;

  /// <summary>收势帧停顿步数。</summary>
  public const int PostCastHoldRepeats = 8;

  /// <summary>甩竿动画规格（硬切，避免叠化重影）。</summary>
  public static SceneCharacterNpcAnimationSpec Spec =>
    SceneCharacterNpcAnimationSpecFactory.CreateInterpHoldSequence(
      BuildFrameSequence(),
      ActionStepSeconds);

  private static int[] BuildFrameSequence()
  {
    var list = new System.Collections.Generic.List<int>(24);
    list.Add(0);
    list.Add(1);
    list.Add(2);
    for (int i = 0; i < PostCastHoldRepeats; i++)
      list.Add(3);
    list.Add(2);
    list.Add(1);
    list.Add(0);
    return list.ToArray();
  }
}
