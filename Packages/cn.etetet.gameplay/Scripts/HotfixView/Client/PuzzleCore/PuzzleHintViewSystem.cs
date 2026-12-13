using DG.Tweening;
using UnityEngine;

namespace ET.Client
{
    /// <summary>显示目标位置的拼图虚影。需要调整已有摆法时，同时标记对应的原拼图。</summary>
    [EntitySystemOf(typeof(PuzzleHintView))]
    public static partial class PuzzleHintViewSystem
    {
        private const float HintAlpha = 0.30f;

        /// <summary>每次只显示一个落点。重复点击时强调同一虚影，并按需重播原拼图闪烁。</summary>
        /// <param name="grid">本次点击对应的棋盘。</param>
        public static void ShowPuzzleHint(this Grid grid)
        {
            if (!grid.IsReady || grid.CompletionPublished || grid.IsCompleted()) return;
            PuzzleHintView active = grid.GetComponent<PuzzleHintView>();
            if (active != null)
            {
                Puzzle piece = grid.GetPuzzle(active.Target.PuzzleId);
                if (piece?.State == PuzzleState.Dragging) return;
                if (piece?.State == PuzzleState.Placed && active.Target.Kind != PuzzleHintKind.Placement)
                {
                    active.Emphasize();
                    active.ShowAdjustment(piece.GetComponent<PuzzleView>().SpriteRenderer);
                    return;
                }
                if (piece?.State == PuzzleState.Tray && active.Target.Kind != PuzzleHintKind.ReturnToTray)
                {
                    active.Emphasize();
                    return;
                }
                active.Dispose();
            }
            if (grid.TryGetHint(out PuzzleHint hint))
            {
                grid.AddComponent<PuzzleHintView, PuzzleHint>(hint);
            }
        }

        /// <summary>在高亮原图之前复制主图，按目标朝向和原点格生成虚影。回托盘时改用拼图根节点的初始位置。</summary>
        [EntitySystem]
        private static void Awake(this PuzzleHintView self, PuzzleHint hint)
        {
            Grid grid = self.GetParent<Grid>();
            PuzzleView piece = grid.GetPuzzle(hint.PuzzleId).GetComponent<PuzzleView>();
            SpriteRenderer source = piece.SpriteRenderer;
            self.Target = hint;
            GridView board = grid.GetComponent<GridView>();
            var ghost = new GameObject("PuzzleHint").AddComponent<SpriteRenderer>();
            self.Renderer = ghost;
            ghost.gameObject.layer = source.gameObject.layer;
            ghost.sprite = source.sprite;
            ghost.sharedMaterial = source.sharedMaterial;
            ghost.drawMode = source.drawMode;
            ghost.size = source.size;
            ghost.flipX = source.flipX;
            ghost.flipY = source.flipY;
            ghost.sortingLayerID = source.sortingLayerID;
            ghost.sortingOrder = PuzzleViewConst.DefaultSortingOrder + 1;
            ghost.color = source.color;
            self.AlignGhost(board, piece);
            ghost.transform.localScale = source.transform.lossyScale;
            ghost.transform.SetParent(board.PuzzleRoot, true);
            self.Emphasize();
            if (hint.Kind != PuzzleHintKind.Placement) self.ShowAdjustment(source);
        }

        /// <summary>棋盘虚影以目标原点格定位，托盘虚影以配置的根节点坐标和当前回位朝向定位。</summary>
        private static void AlignGhost(this PuzzleHintView self, GridView board, PuzzleView piece)
        {
            PuzzleHint hint = self.Target;
            Transform sprite = piece.SpriteRenderer.transform;
            Quaternion rotation = board.PuzzleRoot.rotation * Quaternion.Euler(0f, 0f, -90f * (int)hint.Rotation);
            Quaternion delta = rotation * Quaternion.Inverse(piece.Transform.rotation);
            bool toTray = hint.Kind == PuzzleHintKind.ReturnToTray;
            Vector3 anchor = toTray ? PuzzleTrayHelper.ResolveTrayWorldPosition(piece) : board.GetGridCoordinateWorldPosition(hint.AnchorX, hint.AnchorY);
            Vector3 offset = sprite.position - (toTray ? piece.Transform.position : piece.GetOriginWorldPosition());
            self.Renderer.transform.SetPositionAndRotation(anchor + delta * offset, delta * sprite.rotation);
        }

        /// <summary>让原拼图闪烁三次。重复点击时重播同一段动画，自然结束或中断时还原原色。</summary>
        private static void ShowAdjustment(this PuzzleHintView self, SpriteRenderer source)
        {
            if (DOTween.Restart(self) > 0) return;
            Color original = source.color;
            Color warm = original * new Color(1f, 0.72f, 0.24f, 1f);
            DOTween.To(() => source.color, value => source.color = value, warm, 0.45f)
                    .SetEase(Ease.InOutSine).SetLoops(6, LoopType.Yoyo)
                    .SetTarget(self).SetLink(source.gameObject, LinkBehaviour.KillOnDisable)
                    .OnKill(() =>
                    {
                        if (source != null) source.color = original;
                    });
        }

        /// <summary>只停止本次提示的原拼图闪烁，保留目标虚影供玩家继续拖动对齐。</summary>
        public static void StopAdjustmentFeedback(this PuzzleHintView self)
        {
            DOTween.Kill(self);
        }

        /// <summary>短暂加深虚影后恢复低透明度，连续点击不会叠加动画。</summary>
        private static void Emphasize(this PuzzleHintView self)
        {
            SpriteRenderer ghost = self.Renderer;
            DOTween.Kill(ghost);
            Color color = ghost.color;
            color.a = 0.45f;
            ghost.color = color;
            DOTween.ToAlpha(() => ghost.color, value => ghost.color = value, HintAlpha, 0.35f)
                    .SetTarget(ghost).SetLink(ghost.gameObject);
        }

        /// <summary>提交操作后移除已完成或失效的目标。若仍应回托盘，虚影跟随玩家刚刚旋转后的朝向。</summary>
        public static void CheckPuzzleHint(this Grid grid)
        {
            PuzzleHintView active = grid.GetComponent<PuzzleHintView>();
            if (active == null) return;
            PuzzleHint target = active.Target;
            if (!grid.CanKeepHint(target))
            {
                active.Dispose();
                return;
            }

            active.StopAdjustmentFeedback();
            if (target.Kind != PuzzleHintKind.ReturnToTray) return;
            Puzzle piece = grid.GetPuzzle(target.PuzzleId);
            if (target.Rotation == piece.Rotation) return;
            target.Rotation = piece.Rotation;
            active.Target = target;
            active.AlignGhost(grid.GetComponent<GridView>(), piece.GetComponent<PuzzleView>());
        }

        /// <summary>结束提示时停止原拼图闪烁，只销毁本组件创建的虚影。</summary>
        [EntitySystem]
        private static void Destroy(this PuzzleHintView self)
        {
            self.Target = default;
            self.StopAdjustmentFeedback();
            if (self.Renderer == null) return;
            DOTween.Kill(self.Renderer);
            self.Renderer.gameObject.SetActive(false);
            UnityEngine.Object.Destroy(self.Renderer.gameObject);
            self.Renderer = null;
        }
    }
}
