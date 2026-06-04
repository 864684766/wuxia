using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 全项目 NPC 待机动画统一入口（默认插帧 Hold；未来场景人物均经此绘制）。
/// </summary>
public static class SceneCharacterNpcAnimationDrawer
{
  /// <summary>
  /// 绘制 NPC 待机动画。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="elapsedSeconds">动画已播放秒数。</param>
  /// <param name="spec">动画规格（<see cref="SceneCharacterNpcAnimationSpecFactory"/>）。</param>
  /// <param name="worldBottomCenter">世界脚底中心。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  /// <param name="drawFrame">角色专属单帧绘制（裁剪/缩放/锚点）。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    float elapsedSeconds,
    SceneCharacterNpcAnimationSpec spec,
    Vector2 worldBottomCenter,
    float cameraZoom,
    float layerDepth,
    SceneCharacterNpcFrameDrawer drawFrame)
  {
    var sample = SceneCharacterNpcAnimationSampler.Resolve(elapsedSeconds, spec);
    SceneCharacterNpcAnimationRenderer.Execute(
      spriteBatch,
      sample,
      spec,
      worldBottomCenter,
      cameraZoom,
      layerDepth,
      drawFrame);
  }
}
