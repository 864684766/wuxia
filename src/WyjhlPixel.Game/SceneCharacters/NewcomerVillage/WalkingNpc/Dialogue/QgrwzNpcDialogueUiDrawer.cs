using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Dialogue;

/// <summary>
/// 简易对话 UI（屏幕空间）。
/// </summary>
public static class QgrwzNpcDialogueUiDrawer
{
  /// <summary>
  /// 绘制对话面板。
  /// </summary>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int screenWidth,
    int screenHeight,
    QgrwzNpcDialogueSession session)
  {
    string? line = session.GetCurrentLine(QgrwzNpcDialogueConfig.Lines);
    if (line is null)
      return;
    int panelH = 72;
    int y = screenHeight - panelH - 16;
    var panel = new Rectangle(24, y, screenWidth - 48, panelH);
    spriteBatch.Draw(pixel, panel, new Color(20, 18, 28, 220));
    DrawBorder(spriteBatch, pixel, panel);
    DrawHint(spriteBatch, pixel, panel);
    DrawTextPlaceholder(spriteBatch, pixel, panel, line);
  }

  private static void DrawBorder(SpriteBatch spriteBatch, Texture2D pixel, Rectangle panel)
  {
    var c = new Color(180, 150, 90);
    spriteBatch.Draw(pixel, new Rectangle(panel.X, panel.Y, panel.Width, 2), c);
    spriteBatch.Draw(pixel, new Rectangle(panel.X, panel.Bottom - 2, panel.Width, 2), c);
  }

  private static void DrawHint(SpriteBatch spriteBatch, Texture2D pixel, Rectangle panel)
  {
    var hint = new Rectangle(panel.Right - 90, panel.Y + 8, 80, 14);
    spriteBatch.Draw(pixel, hint, new Color(120, 110, 90, 180));
  }

  private static void DrawTextPlaceholder(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    Rectangle panel,
    string line)
  {
    int barW = System.Math.Min(panel.Width - 32, line.Length * 7 + 16);
    var bar = new Rectangle(panel.X + 16, panel.Y + 28, barW, 18);
    spriteBatch.Draw(pixel, bar, new Color(240, 235, 220, 240));
  }
}
