using System;
using System.Collections.Generic;

namespace FakeConsole
{
    /// <summary>
    /// 界面装备分类按钮与 HeroDB.MDB 物品表 StdMode 的对应关系。
    /// 顺序与 AppSettings.SlotNames 一致。
    /// </summary>
    public static class ItemCategory
    {
        public static bool Match(int slot, int stdMode)
        {
            switch (slot)
            {
                case 0: return stdMode == 5 || stdMode == 6;                          // 武器
                case 1: return stdMode == 10;                                         // 男衣服
                case 2: return stdMode == 11;                                         // 女衣服
                case 3: return stdMode == 16;                                         // 斗笠
                case 4: return stdMode == 15;                                         // 头盔
                case 5: return stdMode == 19 || stdMode == 20 || stdMode == 21;       // 项链
                case 6: return stdMode == 30;                                         // 勋章（30 同时包含勋章/照明物）
                case 7:
                case 8: return stdMode == 24 || stdMode == 26;                        // 左手镯/右手镯
                case 9:
                case 10: return stdMode == 22 || stdMode == 23;                       // 左戒指/右戒指
                case 11: return stdMode == 64;                                        // 腰带
                case 12: return stdMode == 62;                                        // 靴子
                case 13: return stdMode == 53 || stdMode == 63;                       // 宝石
                case 14: return stdMode == 25 || stdMode == 51;                       // 护符（毒符/符）
                case 15: return stdMode == 28;                                        // 马牌
                case 16: return stdMode == 65;                                        // 军鼓
                case 17: return stdMode == 48;                                        // 盾牌
            }
            return false;
        }

        public static List<int> Modes(int slot)
        {
            List<int> list = new List<int>();
            for (int mode = 0; mode <= 255; mode++)
                if (Match(slot, mode)) list.Add(mode);
            return list;
        }
    }
}
