using System;
using DG.Tweening;
using UnityEngine;

namespace ET.Client
{
    [EntitySystemOf(typeof(PuzzleRevealView))]
    public static partial class PuzzleRevealViewSystem
    {
        /// <summary>按解谜路径绑定触发器和可选的回弹目标并同步初始显隐</summary>
        /// <param name="self">当前解谜模型的场景表现</param>
        /// <param name="theme">已实例化的关卡主题，命中路径相对于其根节点</param>
        [EntitySystem]
        private static void Awake(this PuzzleRevealView self, GameObject theme)
        {
            PuzzleRevealComponent reveal = self.GetParent<PuzzleRevealComponent>();
            var paths = reveal.Rule.HitPaths;
            var areas = new Collider2D[paths.Count];
            var targets = new Transform[paths.Count];
            ReferenceCollector bindings = theme != null ? theme.GetComponent<ReferenceCollector>() : null;
            for (int i = 0; i < paths.Count; ++i)
            {
                Transform node = theme != null ? theme.transform.Find(paths[i]) : null;
                Collider2D area = node != null && node.gameObject.activeInHierarchy
                    ? Array.Find(node.GetComponents<Collider2D>(), collider => collider.isTrigger)
                    : null;
                if (area == null)
                {
                    throw new UnityException($"拼图 {reveal.Rule.PuzzleId} 的解谜路径需要一个启用的场景节点和触发碰撞体：{paths[i]}");
                }
                if (Array.IndexOf(areas, area, 0, i) >= 0 || area.GetComponent<GameObjectEntityRef>()?.Entity != null)
                {
                    throw new UnityException($"解谜命中区域已绑定：{paths[i]}");
                }
                areas[i] = area;
                targets[i] = bindings == null ? null : bindings.Get<Transform>($"Punch/{paths[i]}");
            }

            foreach (Collider2D area in areas)
            {
                if (!area.TryGetComponent(out GameObjectEntityRef bridge))
                {
                    bridge = area.gameObject.AddComponent<GameObjectEntityRef>();
                }
                bridge.Entity = self;
            }
            self.HitAreas = areas;
            self.PunchTargets = targets;
            self.PunchTweens = new Tween[paths.Count];
            self.Refresh(false);
        }

        /// <summary>同步拼图显隐和命中区域，在有效交互后触发已绑定道具的回弹</summary>
        /// <param name="self">当前解谜模型的场景表现</param>
        /// <param name="playFeedback">同步已提交的交互时播放反馈，首次绑定时仅同步状态</param>
        public static void Refresh(this PuzzleRevealView self, bool playFeedback)
        {
            PuzzleRevealComponent reveal = self.GetParent<PuzzleRevealComponent>();
            bool locked = reveal.IsLocked;
            reveal.GetParent<Puzzle>().GetComponent<PuzzleView>().GameObject.SetActive(!locked);
            for (int i = 0; i < self.HitAreas.Length; ++i)
            {
                self.HitAreas[i].enabled = locked;
                Transform target = self.PunchTargets[i];
                if (playFeedback && target != null && target.gameObject.activeInHierarchy)
                {
                    self.PlayPunch(i, target);
                }
            }
        }

        /// <summary>从道具原始缩放播放回弹，中断时立即复位</summary>
        private static void PlayPunch(this PuzzleRevealView self, int index, Transform target)
        {
            self.PunchTweens[index]?.Kill();
            Vector3 restScale = target.localScale;
            Vector3 punch = new Vector3(restScale.x * 0.045f, restScale.y * -0.09f, 0f);
            self.PunchTweens[index] = target.DOPunchScale(punch, 0.28f, 4, 0.4f)
                    .SetRecyclable(false)
                    .SetLink(target.gameObject, LinkBehaviour.KillOnDisable)
                    .OnKill(() =>
                    {
                        if (target != null) target.localScale = restScale;
                    });
        }

        /// <summary>关闭此模型的命中区域并停止所有道具回弹</summary>
        [EntitySystem]
        private static void Destroy(this PuzzleRevealView self)
        {
            if (self.HitAreas == null) return;
            foreach (Collider2D area in self.HitAreas)
            {
                if (area == null) continue;
                area.enabled = false;
            }
            foreach (Tween tween in self.PunchTweens) tween?.Kill();
            self.PunchTweens = null;
            self.PunchTargets = null;
            self.HitAreas = null;
        }
    }

    /// <summary>把已提交的解谜进度同步到对应实例的表现。</summary>
    [Event(SceneType.Current)]
    public class PuzzleRevealProgressChanged_RefreshView : AEvent<Scene, PuzzleRevealProgressChanged>
    {
        /// <summary>每次有效点击刷新一次表现，最后一次点击显示原托盘拼图。</summary>
        protected override async ETTask Run(Scene scene, PuzzleRevealProgressChanged args)
        {
            args.Reveal.GetComponent<PuzzleRevealView>()?.Refresh(true);
            await ETTask.CompletedTask;
        }
    }
}
