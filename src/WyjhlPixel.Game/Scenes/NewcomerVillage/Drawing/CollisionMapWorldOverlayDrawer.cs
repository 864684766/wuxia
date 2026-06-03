using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 在游戏镜头下将碰撞 PNG 叠放到村落地图之上。
/// </summary>
public static class CollisionMapWorldOverlayDrawer
{
  /// <summary>
  /// 绘制半透明碰撞层（世界坐标，与底图共用相机矩阵）。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="collisionMap">碰撞底图。</param>
  public static void Draw(SpriteBatch spriteBatch, Texture2D collisionMap)
  {
    var offset = CollisionMapAlignDebugWorldOffsetReader.Read();
    spriteBatch.Draw(
      collisionMap,
      offset,
      NewcomerVillageCollisionAlignDebugConfig.CollisionOverlayTint);
  }
}
