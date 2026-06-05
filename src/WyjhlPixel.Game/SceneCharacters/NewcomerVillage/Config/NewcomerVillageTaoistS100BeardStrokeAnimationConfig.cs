using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 道士 S100 摸胡子：硬切单帧、末帧短暂停顿后收回。
/// </summary>
public static class NewcomerVillageTaoistS100BeardStrokeAnimationConfig
{
  /// <summary>各步时长（秒）。</summary>
  public const float ActionStepSeconds = 0.35f;

  /// <summary>末帧停顿步数。</summary>
  public const int PostStrokeHoldRepeats = 4;

  /// <summary>摸胡子动画规格（硬切，避免叠化重影）。</summary>
  public static SceneCharacterNpcAnimationSpec Spec =>
    SceneCharacterNpcAnimationSpecFactory.CreateInterpHoldSequence(
      BuildFrameSequence(),
      ActionStepSeconds);

  private static int[] BuildFrameSequence()
  {
    var list = new System.Collections.Generic.List<int>(16);
    list.Add(0);
    list.Add(1);
    list.Add(2);
    for (int i = 0; i < PostStrokeHoldRepeats; i++)
      list.Add(3);
    list.Add(2);
    list.Add(1);
    list.Add(0);
    return list.ToArray();
  }
}
