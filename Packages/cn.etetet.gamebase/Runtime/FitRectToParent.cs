using UnityEngine;

namespace ET.Client
{
    /// <summary>将固定设计尺寸的 UI 内容等比缩放到父容器内。内容应使用中心锚点。</summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class FitRectToParent : MonoBehaviour
    {
        /// <summary>页面首次显示或从缓存恢复时适配父容器。</summary>
        private void OnEnable()
        {
            Fit();
        }

        /// <summary>父容器或内容的矩形尺寸变化时重新计算比例。</summary>
        private void OnRectTransformDimensionsChange()
        {
            if (isActiveAndEnabled) Fit();
        }

        /// <summary>选择同时容纳内容宽度和高度的最大等比缩放。</summary>
        private void Fit()
        {
            RectTransform content = (RectTransform)transform;
            if (!(content.parent is RectTransform parent)) return;
            Vector2 available = parent.rect.size;
            Vector2 design = content.rect.size;
            if (design.x <= 0f || design.y <= 0f || available.x <= 0f || available.y <= 0f) return;

            float scale = Mathf.Min(available.x / design.x, available.y / design.y);
            var fittedScale = new Vector3(scale, scale, 1f);
            if (content.localScale != fittedScale) content.localScale = fittedScale;
        }
    }
}
