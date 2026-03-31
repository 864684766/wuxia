using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Core.UI;

public static class UiPrimitives
{
    public static void FillRect(SpriteBatch sb, Texture2D pixel, Rectangle rect, Color color)
        => sb.Draw(pixel, rect, color);

    public static void StrokeRect(SpriteBatch sb, Texture2D pixel, Rectangle rect, Color color, int thickness = 1)
    {
        if (thickness <= 0) return;
        sb.Draw(pixel, new Rectangle(rect.X, rect.Y, rect.Width, thickness), color);
        sb.Draw(pixel, new Rectangle(rect.X, rect.Y + rect.Height - thickness, rect.Width, thickness), color);
        sb.Draw(pixel, new Rectangle(rect.X, rect.Y, thickness, rect.Height), color);
        sb.Draw(pixel, new Rectangle(rect.X + rect.Width - thickness, rect.Y, thickness, rect.Height), color);
    }
}

