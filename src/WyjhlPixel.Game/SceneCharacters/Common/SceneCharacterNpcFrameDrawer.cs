using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 绘制 NPC 动画单帧（由具体角色实现裁剪、缩放与脚底锚定）。
/// </summary>
/// <param name="spriteBatch">批绘制器。</param>
/// <param name="frameIndex">帧索引。</param>
/// <param name="alpha">乘色 Alpha（255 为不透明）。</param>
/// <param name="worldBottomCenter">世界脚底中心。</param>
/// <param name="cameraZoom">相机缩放。</param>
/// <param name="layerDepth">层深度。</param>
public delegate void SceneCharacterNpcFrameDrawer(
  SpriteBatch spriteBatch,
  int frameIndex,
  byte alpha,
  Vector2 worldBottomCenter,
  float cameraZoom,
  float layerDepth);
