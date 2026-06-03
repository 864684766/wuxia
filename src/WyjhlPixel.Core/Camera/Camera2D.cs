using Microsoft.Xna.Framework;

namespace WyjhlPixel.Core.Camera;

/// <summary>
/// 2D 世界相机：逻辑像素坐标下的视点中心、缩放与地图边界。
/// </summary>
public sealed class Camera2D
{
  private int _viewportWidth;
  private int _viewportHeight;

  /// <summary>相机焦点（世界坐标，单位：像素）。</summary>
  public Vector2 Position { get; set; }

  /// <summary>缩放倍数，大于 1 表示放大（可见范围变小）。</summary>
  public float Zoom { get; set; } = 1f;

  /// <summary>世界地图宽高，用于限制相机不露出黑边。</summary>
  public int MapWidth { get; set; }
  public int MapHeight { get; set; }

  /// <summary>
  /// 初始化相机视口尺寸。
  /// </summary>
  /// <param name="viewportWidth">逻辑视口宽。</param>
  /// <param name="viewportHeight">逻辑视口高。</param>
  public void SetViewport(int viewportWidth, int viewportHeight)
  {
    _viewportWidth = viewportWidth;
    _viewportHeight = viewportHeight;
  }

  /// <summary>
  /// 将相机焦点移动到目标点（如主角），并夹紧到地图内。
  /// </summary>
  /// <param name="worldPosition">世界坐标。</param>
  public void Follow(Vector2 worldPosition)
  {
    Position = worldPosition;
    ApplySnapAndBounds();
  }

  /// <summary>将当前位置限制在地图可见范围内。</summary>
  public void ClampToMap()
  {
    Position = CameraBoundsClamp.Clamp(
      Position,
      Zoom,
      _viewportWidth,
      _viewportHeight,
      MapWidth,
      MapHeight);
  }

  /// <summary>夹紧并吸附焦点（供平移镜头等使用）。</summary>
  public void ApplySnapAndBounds()
  {
    Position = CameraSnapAndBoundsApplier.Apply(
      Position,
      Zoom,
      _viewportWidth,
      _viewportHeight,
      MapWidth,
      MapHeight);
  }

  /// <summary>
  /// 生成用于 SpriteBatch.Begin 的变换矩阵。
  /// </summary>
  /// <returns>世界到屏幕的变换矩阵。</returns>
  public Matrix GetTransformMatrix()
  {
    return CameraTransformMatrix.Create(
      Position,
      Zoom,
      _viewportWidth,
      _viewportHeight);
  }
}
