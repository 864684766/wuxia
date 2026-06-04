using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Input;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Dialogue;

/// <summary>
/// 乞丐老人对话交互（E 键）。
/// </summary>
public sealed class QgrwzNpcDialogueController
{
  private readonly QgrwzNpcDialogueSession _session = new();

  /// <summary>是否对话中。</summary>
  public bool IsActive => _session.IsActive;

  /// <summary>当前会话。</summary>
  public QgrwzNpcDialogueSession Session => _session;

  /// <summary>
  /// 处理输入与距离检测。
  /// </summary>
  public void Update(InputState input, QgrwzNpcState npc, Vector2 playerFeet)
  {
    if (_session.IsActive)
    {
      if (input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.E))
        _session.AdvanceOrEnd(QgrwzNpcDialogueConfig.Lines.Length);
      npc.IsPausedForDialogue = true;
      return;
    }
    npc.IsPausedForDialogue = false;
    if (!input.IsKeyPressed(Microsoft.Xna.Framework.Input.Keys.E))
      return;
    float maxDist = QgrwzNpcDialogueConfig.InteractMaxDistancePixels;
    if (Vector2.Distance(npc.Position, playerFeet) > maxDist)
      return;
    _session.Begin();
    npc.IsPausedForDialogue = true;
  }
}
