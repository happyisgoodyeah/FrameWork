using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// SlotView 的创建和绑定逻辑。
    /// </summary>
    [EntitySystemOf(typeof(SlotView))]
    public static partial class SlotViewSystem
    {
        /// <summary>
        /// 绑定棋盘格或拼图格的场景节点，并为障碍格应用配置图片
        /// </summary>
        [EntitySystem]
        private static void Awake(this SlotView self, GameObject prefab, Sprite obstacleSprite)
        {
            self.IsInitialized = false;
            Slot slot = self.GetParent<Slot>();
            if (slot.IsGridSlot())
            {
                self.BindGridSlotView(slot, prefab, obstacleSprite);
                self.IsInitialized = true;
                return;
            }

            if (slot.IsPuzzleSlot())
            {
                self.BindPuzzleSlotView(slot);
                self.IsInitialized = true;
            }
        }

        /// <summary>
        /// 清除初始化状态并释放当前槽位拥有的场景对象
        /// </summary>
        [EntitySystem]
        private static void Destroy(this SlotView self)
        {
            self.IsInitialized = false;
            if (!self.OwnsGameObject || self.GameObject == null)
            {
                return;
            }

            UnityEngine.Object.Destroy(self.GameObject);
        }

        /// <summary>
        /// 实例化棋盘格并将障碍图片绑定到根节点的渲染器
        /// </summary>
        private static void BindGridSlotView(this SlotView self, Slot slot, GameObject prefab, Sprite obstacleSprite)
        {
            Grid grid = slot.GetParent<Grid>();
            GridView gridView = grid.GetComponent<GridView>();
            if (gridView == null)
            {
                throw new UnityException("grid view is required before creating grid slot view");
            }

            GameObject instance = UnityEngine.Object.Instantiate(prefab, gridView.SlotRoot, false);
            if (instance == null)
            {
                throw new UnityException("grid slot prefab instantiate failed");
            }

            instance.name = $"GridSlot_{slot.X}_{slot.Y}";
            instance.transform.localPosition = gridView.GetLocalPosition(slot);

            self.GameObject = instance;
            self.OwnsGameObject = true;
            self.Transform = instance.transform;
            if (obstacleSprite != null)
            {
                if (!instance.TryGetComponent(out SpriteRenderer renderer))
                {
                    throw new UnityException($"障碍格预制体根节点缺少 SpriteRenderer: {prefab.name}");
                }

                renderer.sprite = obstacleSprite;
            }

            BoxCollider2D boxCollider2D = instance.GetComponent<BoxCollider2D>();
            if (boxCollider2D == null)
            {
                throw new UnityException("grid slot prefab must contain BoxCollider2D");
            }

            boxCollider2D.usedByComposite = false;
            self.Collider2D = boxCollider2D;
            self.BindEntityReference();
        }

        /// <summary>
        /// 为 Puzzle Slot 绑定 Puzzle prefab 内已存在的对应结构节点。
        /// </summary>
        private static void BindPuzzleSlotView(this SlotView self, Slot slot)
        {
            Puzzle puzzle = slot.GetParent<Puzzle>();
            PuzzleView puzzleView = puzzle.GetComponent<PuzzleView>();
            if (puzzleView == null)
            {
                throw new UnityException("puzzle view is required before binding puzzle slot view");
            }

            Transform slotAnchor = puzzleView.GetSlotAnchorTransform(slot);
            self.GameObject = slotAnchor != null ? slotAnchor.gameObject : puzzleView.GameObject;
            self.Transform = slotAnchor != null ? slotAnchor : puzzleView.Transform;
            self.Collider2D = self.Transform != null ? self.Transform.GetComponent<Collider2D>() : null;
            self.OwnsGameObject = false;
            self.BindEntityReference();
        }

        /// <summary>
        /// 为当前 SlotView 挂载 Unity 到 ET 的实体桥接组件。
        /// </summary>
        /// <param name="self">当前 SlotView。</param>
        private static void BindEntityReference(this SlotView self)
        {
            if (self.GameObject == null)
            {
                return;
            }

            GameObjectEntityRef entityRef = self.GameObject.GetComponent<GameObjectEntityRef>();
            if (entityRef == null)
            {
                entityRef = self.GameObject.AddComponent<GameObjectEntityRef>();
            }

            if (entityRef == null)
            {
                throw new UnityException($"failed to add GameObjectEntityRef on slot object: {self.GameObject.name}");
            }

            entityRef.Entity = self;
        }
    }
}
