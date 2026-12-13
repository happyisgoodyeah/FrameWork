using System;
using System.Collections.Generic;

namespace ET
{
    /// <summary>
    /// 关卡进度存档数据维护逻辑
    /// </summary>
    [EntitySystemOf(typeof(LevelProgressSaveDataComponent))]
    public static partial class LevelProgressSaveDataComponentSystem
    {
        /// <summary>
        /// 初始化关卡进度存档数据
        /// </summary>
        [EntitySystem]
        private static void Awake(this LevelProgressSaveDataComponent self)
        {
            self.DataVersion = SaveConst.CurrentDataVersion;
            self.UnlockedLevelIds = new List<int>();
            self.PassedLevelIds = new List<int>();
            self.LastModifiedTime = DateTime.Now;
            self.UnlockFirstConfiguredLevel();
        }

        /// <summary>
        /// 按当前选关顺序补齐首关和已通关关卡的下一关，让旧存档能继续追加的关卡。
        /// 缺失进度列表的存档仍交由存档校验拒绝。
        /// </summary>
        /// <param name="self">已反序列化的关卡进度</param>
        [EntitySystem]
        private static void Deserialize(this LevelProgressSaveDataComponent self)
        {
            if (self.UnlockedLevelIds == null || self.PassedLevelIds == null)
            {
                return;
            }

            self.UnlockFirstConfiguredLevel();
            foreach (int passedId in self.PassedLevelIds)
            {
                self.UnlockLevel(GetLevelConfigIdAtOffset(passedId, 1));
            }
        }

        /// <summary>
        /// 判断关卡是否已经解锁
        /// </summary>
        /// <param name="self">关卡进度存档数据</param>
        /// <param name="gridConfigId">Grid 配置 id</param>
        /// <returns>是否已解锁</returns>
        public static bool IsLevelUnlocked(this LevelProgressSaveDataComponent self, int gridConfigId)
        {
            return self.UnlockedLevelIds.Contains(gridConfigId);
        }

        /// <summary>
        /// 判断关卡是否已经通关
        /// </summary>
        /// <param name="self">关卡进度存档数据</param>
        /// <param name="gridConfigId">Grid 配置 id</param>
        /// <returns>是否已通关</returns>
        public static bool IsLevelPassed(this LevelProgressSaveDataComponent self, int gridConfigId)
        {
            return self.PassedLevelIds.Contains(gridConfigId);
        }

        /// <summary>
        /// 标记关卡已通关并解锁下一关
        /// </summary>
        /// <param name="self">关卡进度存档数据</param>
        /// <param name="gridConfigId">Grid 配置 id</param>
        public static void PassLevel(this LevelProgressSaveDataComponent self, int gridConfigId)
        {
            if (!self.PassedLevelIds.Contains(gridConfigId))
            {
                self.PassedLevelIds.Add(gridConfigId);
            }

            self.UnlockLevel(gridConfigId);
            int nextLevelId = GetLevelConfigIdAtOffset(gridConfigId, 1);
            if (nextLevelId > 0)
            {
                self.UnlockLevel(nextLevelId);
            }

            self.LastModifiedTime = DateTime.Now;
        }

        /// <summary>
        /// 解锁指定关卡
        /// </summary>
        /// <param name="self">关卡进度存档数据</param>
        /// <param name="gridConfigId">Grid 配置 id</param>
        private static void UnlockLevel(this LevelProgressSaveDataComponent self, int gridConfigId)
        {
            if (gridConfigId > 0 && !self.UnlockedLevelIds.Contains(gridConfigId))
            {
                self.UnlockedLevelIds.Add(gridConfigId);
            }
        }

        /// <summary>
        /// 确保首个配置关卡默认解锁
        /// </summary>
        /// <param name="self">关卡进度存档数据</param>
        private static void UnlockFirstConfiguredLevel(this LevelProgressSaveDataComponent self)
        {
            List<GridConfig> dataList = GridConfigCategory.Instance.DataList;
            if (dataList is { Count: > 0 })
            {
                self.UnlockLevel(dataList[0].Id);
            }
        }

        /// <summary>
        /// 按选关列表中的相对位置获取关卡配置 ID。存档解锁和通关导航共用此顺序。
        /// </summary>
        /// <param name="gridConfigId">当前 Grid 配置 id</param>
        /// <param name="offset">相对当前关卡的行数，上一关为 -1，下一关为 1。</param>
        /// <returns>目标关卡配置 ID。当前关卡不存在或目标超出列表时返回 0。</returns>
        public static int GetLevelConfigIdAtOffset(int gridConfigId, int offset)
        {
            List<GridConfig> dataList = GridConfigCategory.Instance.DataList;
            for (int i = 0; i < dataList.Count; ++i)
            {
                if (dataList[i].Id == gridConfigId)
                {
                    int target = i + offset;
                    return target >= 0 && target < dataList.Count ? dataList[target].Id : 0;
                }
            }

            return 0;
        }
    }
}
