using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农夫呼吸：固定时间轴（默认硬切，可选叠化）。
/// </summary>
public static class NewcomerVillageFarmerBreathSmoothCrossfadeDrawer
{
  /// <summary>
  /// 绘制呼吸动画。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="elapsedSeconds">动画秒数。</param>
  /// <param name="worldFeet">世界脚底。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    float elapsedSeconds,
    Vector2 worldFeet,
    float cameraZoom,
    float layerDepth)
  {
    var sample = NewcomerVillageFarmerBreathTimelinePlaybackResolver.Resolve(elapsedSeconds);
    NewcomerVillageFarmerBreathTimelinePlaybackExecutor.Execute(
      spriteBatch, texture, sample, worldFeet, cameraZoom, layerDepth);
  }
}
