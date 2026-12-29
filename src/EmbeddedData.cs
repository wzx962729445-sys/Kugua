using System;
using System.Collections.Generic;
namespace FakeConsole {
  public static class Embedded {
    public static readonly string[] DummyNames = new string[] {
      @"欧阳敬雪", @"一个人与他的猪", @"梦回云泽", @"憨态可掬", @"毫不留情", @"秀出谁的风采", @"莫装逼", @"坏蛋奈落", @"冰封地狱", @"需要人爱的女孩", @"海吃海喝", @"荆柯守_", @"嫖客", @"小宁宁", @"大棒棒", @"零度的超越", @"游戏王", @"倔强的咸菜饼", @"德不羁", @"夜深", @"七草之秋", @"那晚夜太美", @"树袋冰冰", @"热情达人", @"甘之如饴", @"一个好人法师", @"卖棺材的小毛孩", @"蝶恋花蕊", @"不动的大电视机", @"翔哥萌不二", @"太单纯", @"心生日月", @"资讯中", @"飞机的寂寞", @"梦里挑灯看剑", @"极限挑战", @"他一笑如清风过", @"翻云覆雨", @"东北三圣", @"星哥", @"哥哥我爆你菊花", @"稻草人", @"死去的帝王", @"风之清响", @"狐狸的悲剧", @"弦已断有谁听", @"吉川奈", @"风格瑞特", @"风兮前侣", @"苏木遮风", @"潇洒哥哥", @"手上的天空", @"情话太煽情", @"落寞的小雨", @"哥就封你的号", @"电脑大狂人", @"哥哥就是帅", @"别打我", @"我本想低调", @"得意斋主人", @"消逝的忧愁", @"红颜", @"卑鄙的五", @"大哥别打我", @"名字有好长", @"芊芊的兔子", @"你那勾魂的眼", @"在车上的人", @"哭泣的老神仙", @"带尼去遛狗", @"我爱大保健", @"两天不上网", @"棒子", @"傲霸皇太子", @"温柔小龙", @"迷醉清风", @"小猪老公的老婆", @"老是被人欺负", @"老衲大叔控", @"嘎子", @"正在崛起的馬甲", @"死了的神", @"陪着蜗牛跑百米", @"人见人爱", @"群仔哈哈哈", @"空中飞人", @"不差钱", @"屌丝来了", @"原地杠", @"小桃我的最爱", @"出轨男的的小马甲", @"只打怪不打架", @"一往情深", @"多情人的话", @"一梦二三年", @"转弯遇到怪", @"最长有多长", @"剑啸西风", @"摸奶小能手", @"掌心的叶子", @"各种内涵各种有", @"下里巴人与白雪", @"夕阳无限", @"落色祭奈", @"香花晓雪", @"善良的大男人", @"雷人娘娘", @"会这样啊", @"出租情人节", @"天堂的那一天", @"霸国者", @"你就是傻逼", @"我是为人", @"卖粥大婶", @"砍全服", @"今天去约炮", @"横刀立马", @"传奇霸主", @"立入禁止", @"龙襟卫第一高手", @"一刀你就没了", @"顶流玩家", @"时间辉苍", @"木子梦贞", @"哥心里有个女人", @"真我之刘亦峰", @"王大大", @"个人加快了", @"思考的秤子", @"盘他求", @"狂魔", @"屠龙战天下", @"宿命的叹息", @"隐隐约约的伤", @"传奇老玩家", @"青春册上记账", @"干你没商量", @"哈佛大师", @"有些存在感", @"三鹿奶头", @"莫欺少年穷", @"隔壁老王啊", @"如果只是空欢喜", @"哥特式杀马特", @"传说中的大马甲", @"空转多才是硬道理", @"地狱情人", @"聪明糊涂心", @"人帅爆率高", @"风轻云淡", @"时时关心", @"部落首席萨满", @"龙霸义搏云天", @"菰夜蓅煋", @"我只是小盒子", @"睡不着觉逮老鼠", @"你只是个烧饼", @"你没看错土豪哥", @"兮兮兮兮兮梦", @"将军", @"花泪", @"魔吧第一受", @"无赖凡人", @"打发时间而已", @"无聊—大蒜", @"青荷只能是我的", @"矫情", @"南洛人", @"鳄鱼的哈喇子", @"实在无名可起了", @"火龙霸主", @"炎凉", @"大力", @"优乐美", @"那一点的风情", @"蹲厕所撸管", @"黑色信笺", @"黑刀", @"我动了你的馍馍", @"爆爆爆", @"飞去天之涯", @"我靠猪都上树了", @"哥哥飘过", @"小迈水盗", @"今夜无人入被", @"无敌神手", @"好玩吗", @"新教主诞生", @"缠绵", @"琴湖边打酱油的", @"羽飘飞", @"人在即无限", @"独倚巍楼望江山", @"裙下之臣", @"套路王", @"老衲法号", @"社会你王哥", @"夜色情爱", @"梦一场天长地久", @"加入蜗牛", @"囧囧的猪头", @"我爱纯果乐", @"不再流浪", @"一起来嗨皮", @"山大王萨鲁法尔", @"日珦秋", @"小鸟大人", @"俊爷", @"战无不胜", @"黑色曼巴", @"我就来看看", @"砍一会就走", @"潇洒的魔兽", @"静听〆细水长流", @"别别别好吗", @"落花伤逝的悲哀", @"谬你风", @"嘴角的血痕", @"爱情有甜有苦", @"达纳苏斯的群星", @"月上落雪", @"专业品论", @"小超人鹏鹏悦悦", @"哥的名字叫一血", @"嘴角残留的笑", @"小伤是咩孖", @"风雨无阻", @"不差钱的", @"你真狗", @"暗黑老大哥", @"粉嘟嘟哒黑木耳", @"我就欠人捶", @"威哥", @"神寂锅", @"狗日的", @"赵雨涛", @"拿菜刀的兔子", @"晚上是幻觉", @"找兄弟一起玩", @"翰林院的家人", @"曹俊不是人", @"麻豆传媒", @"绝杀", @"李明阳", @"我来了啊", @"无尽的前夕", @"力王", @"暗火毁灭", @"刘梦雯", @"烧饼米拉诺", @"九阴真精", @"午夜阳光有点晒", @"别装逼", @"大脸", @"雪夜烽", @"安眠在惊蛰立夏", @"不用魔法的魔女", @"尼玛真相在哪", @"月下清风", @"自编人生", @"可乐三杯", @"今天好超人", @"黄鼠狼的微笑", @"风骚走位", @"美杜莎女王"
    };
    public static readonly Dictionary<string,string> ExtraFiles = new Dictionary<string,string> {
      { @"假人穿戴\战士佩戴列表.txt", @"圣战项链
圣战手镯
圣战戒指
圣战腰带
圣战靴子
圣战项链★
圣战手镯★
圣战戒指★
圣战腰带★
圣战靴子★
圣战项链★★
圣战手镯★★
圣战戒指★★
圣战腰带★★
圣战靴子★★
圣战项链★★★
圣战手镯★★★
圣战戒指★★★
圣战腰带★★★
圣战靴子★★★
屠龙
天魔神甲
圣战宝甲
屠龙★
天魔神甲★
圣战宝甲★
屠龙★★
天魔神甲★★
圣战宝甲★★
屠龙★★★
天魔神甲★★★
圣战宝甲★★★
热血战刃
热血战甲
热血战衣
热血战链
热血战镯
热血战戒
热血战带
热血战靴" },
      { @"假人穿戴\法师佩戴列表.txt", @"圣战项链
圣战手镯
圣战戒指
圣战腰带
圣战靴子
圣战项链★
圣战手镯★
圣战戒指★
圣战腰带★
圣战靴子★
圣战项链★★
圣战手镯★★
圣战戒指★★
圣战腰带★★
圣战靴子★★
圣战项链★★★
圣战手镯★★★
圣战戒指★★★
圣战腰带★★★
圣战靴子★★★
屠龙
天魔神甲
圣战宝甲
屠龙★
天魔神甲★
圣战宝甲★
屠龙★★
天魔神甲★★
圣战宝甲★★
屠龙★★★
天魔神甲★★★
圣战宝甲★★★
热血战刃
热血战甲
热血战衣
热血战链
热血战镯
热血战戒
热血战带
热血战靴" },
      { @"假人穿戴\穿戴军鼓系列.txt", @"[@拾取军鼓触发]
{

#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$军鼓名称)>
#ACT
DELAYGOTO 100 @战士替换军鼓
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$军鼓名称)>
#ACT
;DELAYGOTO 100 @法师替换军鼓
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$军鼓名称)>
#ACT
;DELAYGOTO 100 @道士替换军鼓
BREAK
;-------------------------------------------------
[@战士替换军鼓]
#IF
CHECKUSEITEM 14
#ACT
MOV N73 <$DC>
MOV M73 <$MAXDC>
MOV S$原始军鼓 <$DRUM>
AutoTakeOnItem <$STR(S$军鼓名称)> 14
#ELSEACT
AutoTakeOnItem <$STR(S$军鼓名称)> 14
DELAYGOTO 1 @保存军鼓数据
BREAK

#IF
LARGE <$MAXDC> M73
#ACT
DELAYGOTO 1 @保存军鼓数据
BREAK

#IF
LARGE <$DC> N73
#ACT
DELAYGOTO 1 @保存军鼓数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始军鼓)> 14

;-------------------------------------------------

[@法师替换军鼓]
#IF
CHECKUSEITEM 14
#ACT
MOV N73 <$MC>
MOV M73 <$MAXMC>
MOV S$原始军鼓 <$DRUM>
AutoTakeOnItem <$STR(S$军鼓名称)> 14
#ELSEACT
AutoTakeOnItem <$STR(S$军鼓名称)> 14
DELAYGOTO 1 @保存军鼓数据
BREAK

#IF
LARGE <$MAXMC> M73
#ACT
DELAYGOTO 1 @保存军鼓数据
BREAK

#IF
LARGE <$MC> N73
#ACT
DELAYGOTO 1 @保存军鼓数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始军鼓)> 14

;-------------------------------------------------

[@道士替换军鼓]
#IF
CHECKUSEITEM 14
#ACT
MOV N73 <$SC>
MOV M73 <$MAXSC>
MOV S$原始军鼓 <$DRUM>
AutoTakeOnItem <$STR(S$军鼓名称)> 14
#ELSEACT
AutoTakeOnItem <$STR(S$军鼓名称)> 14
DELAYGOTO 1 @保存军鼓数据
BREAK

#IF
LARGE <$MAXSC> M73
#ACT
DELAYGOTO 1 @保存军鼓数据
BREAK

#IF
LARGE <$SC> N73
#ACT
DELAYGOTO 1 @保存军鼓数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始军鼓)> 14


}
" },
      { @"假人穿戴\穿戴列表\军鼓.txt", @"一星圣石
二星圣石
三星圣石
四星圣石
五星圣石" },
      { @"假人穿戴\穿戴列表\勋章.txt", @"爱情鲜花
爱情鲜花★
爱情鲜花★★
爱情鲜花★★★
超级爱情鲜花" },
      { @"假人穿戴\穿戴列表\头盔.txt", @"" },
      { @"假人穿戴\穿戴列表\宝石.txt", @"魔血石
魔血石★
魔血石★★
魔血石★★★
超级魔血石" },
      { @"假人穿戴\穿戴列表\戒指.txt", @"圣战戒指
法神戒指
天尊戒指
圣战戒指★
法神戒指★
天尊戒指★
圣战戒指★★
法神戒指★★
天尊戒指★★
圣战戒指★★★
法神戒指★★★
天尊戒指★★★
热血战戒
热血魔戒
热血道戒" },
      { @"假人穿戴\穿戴列表\手镯.txt", @"圣战手镯
法神手镯
天尊手镯
天尊手镯★
圣战手镯★
法神手镯★
天尊手镯★★
圣战手镯★★
法神手镯★★
天尊手镯★★★
圣战手镯★★★
法神手镯★★★
热血战镯
热血魔镯
热血道镯" },
      { @"假人穿戴\穿戴列表\斗笠.txt", @"
" },
      { @"假人穿戴\穿戴列表\武器.txt", @"屠龙
逍遥扇
嗜魂法杖
屠龙★
逍遥扇★
嗜魂法杖★
屠龙★★
逍遥扇★★
嗜魂法杖★★
屠龙★★★
逍遥扇★★★
嗜魂法杖★★★
热血战刃
热血魔刃
热血道刃" },
      { @"假人穿戴\穿戴列表\毒符.txt", @"玛法兵符
玛法兵符★
玛法兵符★★
玛法兵符★★★
超级玛法兵符" },
      { @"假人穿戴\穿戴列表\盔甲.txt", @"天魔神甲
法神披风
天尊道袍
天魔神甲★
法神披风★
天尊道袍★
天魔神甲★★
法神披风★★
天尊道袍★★
天魔神甲★★★
法神披风★★★
天尊道袍★★★
热血战甲
热血魔甲
热血道甲" },
      { @"假人穿戴\穿戴列表\盔甲女.txt", @"圣战宝甲
霓裳羽衣
天师长袍
圣战宝甲★
霓裳羽衣★
天师长袍★
圣战宝甲★★
霓裳羽衣★★
天师长袍★★
圣战宝甲★★★
霓裳羽衣★★★
天师长袍★★★
热血战衣
热血魔衣
热血道衣" },
      { @"假人穿戴\穿戴列表\盾牌.txt", @"" },
      { @"假人穿戴\穿戴列表\腰带.txt", @"祖玛腰带
赤月腰带
圣战腰带★
法神腰带★
天尊腰带★
圣战腰带★★
法神腰带★★
天尊腰带★★
圣战腰带★★★
法神腰带★★★
天尊腰带★★★
热血战带
热血魔带
热血道带" },
      { @"假人穿戴\穿戴列表\靴子.txt", @"祖玛靴子
赤月靴子
圣战靴子★
法神靴子★
天尊靴子★
圣战靴子★★
法神靴子★★
天尊靴子★★
圣战靴子★★★
法神靴子★★★
天尊靴子★★★
热血战靴
热血魔靴
热血道靴" },
      { @"假人穿戴\穿戴列表\项链.txt", @"圣战项链
法神项链
天尊项链
圣战项链★
法神项链★
天尊项链★
圣战项链★★
法神项链★★
天尊项链★★
圣战项链★★★
法神项链★★★
天尊项链★★★
热血战链
热血魔链
热血道链" },
      { @"假人穿戴\穿戴列表\马牌.txt", @"锦鲤化龙
锦鲤化龙★
锦鲤化龙★★
锦鲤化龙★★★
超级锦鲤化龙" },
      { @"假人穿戴\穿戴勋章系列.txt", @"[@拾取勋章触发]
{

#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$勋章名称)>
#ACT
DELAYGOTO 100 @战士替换勋章
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$勋章名称)>
#ACT
;DELAYGOTO 100 @法师替换勋章
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$勋章名称)>
#ACT
;DELAYGOTO 100 @道士替换勋章
BREAK
;-------------------------------------------------
[@战士替换勋章]
#IF
CHECKUSEITEM 2
#ACT
MOV N62 <$DC>
MOV M62 <$MAXDC>
MOV S$原始勋章 <$RIGHTHAND>
AutoTakeOnItem <$STR(S$勋章名称)> 2
#ELSEACT
AutoTakeOnItem <$STR(S$勋章名称)> 2
DELAYGOTO 1 @保存勋章数据
BREAK

#IF
LARGE <$MAXDC> M62
#ACT
DELAYGOTO 1 @保存勋章数据
BREAK

#IF
LARGE <$DC> N62
#ACT
DELAYGOTO 1 @保存勋章数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始勋章)> 2

;-------------------------------------------------

[@法师替换勋章]
#IF
CHECKUSEITEM 2
#ACT
MOV N62 <$MC>
MOV M62 <$MAXMC>
MOV S$原始勋章 <$RIGHTHAND>
AutoTakeOnItem <$STR(S$勋章名称)> 2
#ELSEACT
AutoTakeOnItem <$STR(S$勋章名称)> 2
DELAYGOTO 1 @保存勋章数据
BREAK

#IF
LARGE <$MAXMC> M62
#ACT
DELAYGOTO 1 @保存勋章数据
BREAK

#IF
LARGE <$MC> N62
#ACT
DELAYGOTO 1 @保存勋章数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始勋章)> 2
BREAK
;-------------------------------------------------

[@道士替换勋章]
#IF
CHECKUSEITEM 2
#ACT
MOV N62 <$SC>
MOV M62 <$MAXSC>
MOV S$原始勋章 <$RIGHTHAND>
AutoTakeOnItem <$STR(S$勋章名称)> 2
#ELSEACT
AutoTakeOnItem <$STR(S$勋章名称)> 2
DELAYGOTO 1 @保存勋章数据
BREAK

#IF
LARGE <$MAXSC> M62
#ACT
DELAYGOTO 1 @保存勋章数据
BREAK

#IF
LARGE <$SC> N62
#ACT
DELAYGOTO 1 @保存勋章数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始勋章)> 2

;-------------------------------------------------


}
" },
      { @"假人穿戴\穿戴头盔系列.txt", @"[@拾取头盔触发]
{


#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$头盔名称)>
#ACT
DELAYGOTO 100 @战士替换头盔
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$头盔名称)>
#ACT
;DELAYGOTO 100 @法师替换头盔
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$头盔名称)>
#ACT
;DELAYGOTO 100 @道士替换头盔
BREAK
;-------------------------------------------------
[@战士替换头盔]
#IF
CHECKUSEITEM 4
#ACT
MOV N64 <$DC>
MOV M64 <$MAXDC>
MOV S$原始头盔 <$HELMET>
AutoTakeOnItem <$STR(S$头盔名称)> 4
#ELSEACT
AutoTakeOnItem <$STR(S$头盔名称)> 4
DELAYGOTO 1 @保存头盔数据
BREAK

#IF
LARGE <$MAXDC> M64
#ACT
DELAYGOTO 1 @保存头盔数据
BREAK

#IF
LARGE <$DC> N64
#ACT
DELAYGOTO 1 @保存头盔数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始头盔)> 4
BREAK

;-------------------------------------------------

[@法师替换头盔]
#IF
CHECKUSEITEM 4
#ACT
MOV N64 <$MC>
MOV M64 <$MAXMC>
MOV S$原始头盔 <$HELMET>
AutoTakeOnItem <$STR(S$头盔名称)> 4
#ELSEACT
AutoTakeOnItem <$STR(S$头盔名称)> 4
DELAYGOTO 1 @保存头盔数据
BREAK

#IF
LARGE <$MAXMC> M64
#ACT
DELAYGOTO 1 @保存头盔数据
BREAK

#IF
LARGE <$MC> N64
#ACT
DELAYGOTO 1 @保存头盔数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始头盔)> 4
BREAK

;-------------------------------------------------

[@道士替换头盔]
#IF
CHECKUSEITEM 4
#ACT
MOV N64 <$SC>
MOV M64 <$MAXSC>
MOV S$原始头盔 <$HELMET>
AutoTakeOnItem <$STR(S$头盔名称)> 4
#ELSEACT
AutoTakeOnItem <$STR(S$头盔名称)> 4
DELAYGOTO 1 @保存头盔数据
BREAK

#IF
LARGE <$MAXSC> M64
#ACT
DELAYGOTO 1 @保存头盔数据
BREAK

#IF
LARGE <$SC> N64
#ACT
DELAYGOTO 1 @保存头盔数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始头盔)> 4
BREAK


}
" },
      { @"假人穿戴\穿戴宝石系列.txt", @"[@拾取宝石触发]
{

#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$宝石名称)>
#ACT
DELAYGOTO 100 @战士替换宝石
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$宝石名称)>
#ACT
;DELAYGOTO 100 @法师替换宝石
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$宝石名称)>
#ACT
;DELAYGOTO 100 @道士替换宝石
BREAK
;-------------------------------------------------
[@战士替换宝石]
#IF
CHECKUSEITEM 12
#ACT
MOV N72 <$DC>
MOV M72 <$MAXDC>
MOV S$原始宝石 <$CHARM>
AutoTakeOnItem <$STR(S$宝石名称)> 12
#ELSEACT
AutoTakeOnItem <$STR(S$宝石名称)> 12
DELAYGOTO 1 @保存宝石数据
BREAK

#IF
LARGE <$MAXDC> M72
#ACT
DELAYGOTO 1 @保存宝石数据
BREAK

#IF
LARGE <$DC> N72
#ACT
DELAYGOTO 1 @保存宝石数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始宝石)> 12

;-------------------------------------------------

[@法师替换宝石]
#IF
CHECKUSEITEM 12
#ACT
MOV N72 <$MC>
MOV M72 <$MAXMC>
MOV S$原始宝石 <$CHARM>
AutoTakeOnItem <$STR(S$宝石名称)> 12
#ELSEACT
AutoTakeOnItem <$STR(S$宝石名称)> 12
DELAYGOTO 1 @保存宝石数据
BREAK

#IF
LARGE <$MAXMC> M72
#ACT
DELAYGOTO 1 @保存宝石数据
BREAK

#IF
LARGE <$MC> N72
#ACT
DELAYGOTO 1 @保存宝石数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始宝石)> 12

;-------------------------------------------------

[@道士替换宝石]
#IF
CHECKUSEITEM 12
#ACT
MOV N72 <$SC>
MOV M72 <$MAXSC>
MOV S$原始宝石 <$CHARM>
AutoTakeOnItem <$STR(S$宝石名称)> 12
#ELSEACT
AutoTakeOnItem <$STR(S$宝石名称)> 12
DELAYGOTO 1 @保存宝石数据
BREAK

#IF
LARGE <$MAXSC> M72
#ACT
DELAYGOTO 1 @保存宝石数据
BREAK

#IF
LARGE <$SC> N72
#ACT
DELAYGOTO 1 @保存宝石数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始宝石)> 12


}
" },
      { @"假人穿戴\穿戴戒指系列.txt", @"[@拾取戒指触发]
{
#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$戒指名称)>
#ACT
DELAYGOTO 100 @战士替换戒指
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$戒指名称)>
#ACT
;DELAYGOTO 100 @法师替换戒指
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$戒指名称)>
#ACT
;DELAYGOTO 100 @道士替换戒指
BREAK
;-------------------------------------------------
[@战士替换戒指]
#IF
CHECKUSEITEM 8
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$戒指名称)> 8
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
CHECKUSEITEM 7
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$戒指名称)> 7
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
EQUAL <$STR(S$戒指名称)> <$RING_R>
EQUAL <$STR(S$戒指名称)> <$RING_L>
#ACT
MOV N68 <$DC>
MOV M68 <$MAXDC>
MOV S$原始戒指 <$RING_R>
AutoTakeOnItem <$STR(S$戒指名称)> 8
GOTO @战士替换戒指8
BREAK

#IF
NOT EQUAL <$STR(S$戒指名称)> <$RING_R>
#ACT
MOV N68 <$DC>
MOV M68 <$MAXDC>
MOV S$原始戒指 <$RING_R>
AutoTakeOnItem <$STR(S$戒指名称)> 8
GOTO @战士替换戒指8
BREAK

#IF
NOT EQUAL <$STR(S$戒指名称)> <$RING_L>
#ACT
MOV N67 <$DC>
MOV M67 <$MAXDC>
MOV S$原始戒指 <$RING_L>
AutoTakeOnItem <$STR(S$戒指名称)> 7
GOTO @战士替换戒指7
BREAK

[@战士替换戒指8]
#IF
LARGE <$MAXDC> M68
#ACT
AutoTakeOnItem <$STR(S$原始戒指)> 7
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
LARGE <$DC> N68
#ACT
AutoTakeOnItem <$STR(S$原始戒指)> 7
DELAYGOTO 1 @保存戒指数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始戒指)> 8

#IF
NOT EQUAL <$STR(S$戒指名称)> <$RING_L>
#ACT
MOV N67 <$DC>
MOV M67 <$MAXDC>
MOV S$原始戒指 <$RING_L>
AutoTakeOnItem <$STR(S$戒指名称)> 7
GOTO @战士替换戒指7
BREAK

[@战士替换戒指7]
#IF
LARGE <$MAXDC> M67
#ACT
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
LARGE <$DC> N67
#ACT
DELAYGOTO 1 @保存戒指数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始戒指)> 7
BREAK

;-------------------------------------------------

[@法师替换戒指]
#IF
CHECKUSEITEM 8
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$戒指名称)> 8
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
CHECKUSEITEM 7
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$戒指名称)> 7
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
EQUAL <$STR(S$戒指名称)> <$RING_R>
EQUAL <$STR(S$戒指名称)> <$RING_L>
#ACT
MOV N68 <$MC>
MOV M68 <$MAXMC>
MOV S$原始戒指 <$RING_R>
AutoTakeOnItem <$STR(S$戒指名称)> 8
GOTO @法师替换戒指8
BREAK

#IF
NOT EQUAL <$STR(S$戒指名称)> <$RING_R>
#ACT
MOV N68 <$MC>
MOV M68 <$MAXMC>
MOV S$原始戒指 <$RING_R>
AutoTakeOnItem <$STR(S$戒指名称)> 8
GOTO @法师替换戒指8
BREAK

#IF
NOT EQUAL <$STR(S$戒指名称)> <$RING_L>
#ACT
MOV N67 <$MC>
MOV M67 <$MAXMC>
MOV S$原始戒指 <$RING_L>
AutoTakeOnItem <$STR(S$戒指名称)> 7
GOTO @法师替换戒指7
BREAK

[@法师替换戒指8]
#IF
LARGE <$MAXMC> M68
#ACT
AutoTakeOnItem <$STR(S$原始戒指)> 7
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
LARGE <$MC> N68
#ACT
AutoTakeOnItem <$STR(S$原始戒指)> 7
DELAYGOTO 1 @保存戒指数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始戒指)> 8

#IF
NOT EQUAL <$STR(S$戒指名称)> <$RING_L>
#ACT
MOV N67 <$MC>
MOV M67 <$MAXMC>
MOV S$原始戒指 <$RING_L>
AutoTakeOnItem <$STR(S$戒指名称)> 7
GOTO @法师替换戒指7
BREAK

[@法师替换戒指7]
#IF
LARGE <$MAXMC> M67
#ACT
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
LARGE <$MC> N67
#ACT
DELAYGOTO 1 @保存戒指数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始戒指)> 7
BREAK

;-------------------------------------------------

[@道士替换戒指]
#IF
CHECKUSEITEM 8
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$戒指名称)> 8
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
CHECKUSEITEM 7
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$戒指名称)> 7
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
EQUAL <$STR(S$戒指名称)> <$RING_R>
EQUAL <$STR(S$戒指名称)> <$RING_L>
#ACT
MOV N68 <$SC>
MOV M68 <$MAXSC>
MOV S$原始戒指 <$RING_R>
AutoTakeOnItem <$STR(S$戒指名称)> 8
GOTO @道士替换戒指8
BREAK

#IF
NOT EQUAL <$STR(S$戒指名称)> <$RING_R>
#ACT
MOV N68 <$SC>
MOV M68 <$MAXSC>
MOV S$原始戒指 <$RING_R>
AutoTakeOnItem <$STR(S$戒指名称)> 8
GOTO @道士替换戒指8
BREAK

#IF
NOT EQUAL <$STR(S$戒指名称)> <$RING_L>
#ACT
MOV N67 <$SC>
MOV M67 <$MAXSC>
MOV S$原始戒指 <$RING_L>
AutoTakeOnItem <$STR(S$戒指名称)> 7
GOTO @道士替换戒指7
BREAK

[@道士替换戒指8]
#IF
LARGE <$MAXSC> M68
#ACT
AutoTakeOnItem <$STR(S$原始戒指)> 7
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
LARGE <$SC> N68
#ACT
AutoTakeOnItem <$STR(S$原始戒指)> 7
DELAYGOTO 1 @保存戒指数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始戒指)> 8

#IF
NOT EQUAL <$STR(S$戒指名称)> <$RING_L>
#ACT
MOV N67 <$SC>
MOV M67 <$MAXSC>
MOV S$原始戒指 <$RING_L>
AutoTakeOnItem <$STR(S$戒指名称)> 7
GOTO @道士替换戒指7
BREAK

[@道士替换戒指7]
#IF
LARGE <$MAXSC> M67
#ACT
DELAYGOTO 1 @保存戒指数据
BREAK

#IF
LARGE <$SC> N67
#ACT
DELAYGOTO 1 @保存戒指数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始戒指)> 7
BREAK

;-------------------------------------------------

}
" },
      { @"假人穿戴\穿戴手镯系列.txt", @"[@拾取手镯触发]
{
#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$手镯名称)>
#ACT
DELAYGOTO 100 @战士替换手镯
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$手镯名称)>
#ACT
;DELAYGOTO 100 @法师替换手镯
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$手镯名称)>
#ACT
;DELAYGOTO 100 @道士替换手镯
BREAK
;-------------------------------------------------
[@战士替换手镯]
#IF
CHECKUSEITEM 6
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$手镯名称)> 6
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
CHECKUSEITEM 5
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$手镯名称)> 5
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
EQUAL <$STR(S$手镯名称)> <$ARMRING_R>
EQUAL <$STR(S$手镯名称)> <$ARMRING_L>
#ACT
MOV N66 <$DC>
MOV M66 <$MAXDC>
MOV S$原始手镯 <$ARMRING_R>
AutoTakeOnItem <$STR(S$手镯名称)> 6
GOTO @战士替换手镯6
BREAK

#IF
NOT EQUAL <$STR(S$手镯名称)> <$ARMRING_R>
#ACT
MOV N66 <$DC>
MOV M66 <$MAXDC>
MOV S$原始手镯 <$ARMRING_R>
AutoTakeOnItem <$STR(S$手镯名称)> 6
GOTO @战士替换手镯6
BREAK

#IF
NOT EQUAL <$STR(S$手镯名称)> <$ARMRING_L>
#ACT
MOV N65 <$DC>
MOV M65 <$MAXDC>
MOV S$原始手镯 <$ARMRING_L>
AutoTakeOnItem <$STR(S$手镯名称)> 5
GOTO @战士替换手镯5
BREAK

[@战士替换手镯6]
#IF
LARGE <$MAXDC> M66
#ACT
AutoTakeOnItem <$STR(S$原始手镯)> 5
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
LARGE <$DC> N66
#ACT
AutoTakeOnItem <$STR(S$原始手镯)> 5
DELAYGOTO 1 @保存手镯数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始手镯)> 6

#IF
NOT EQUAL <$STR(S$手镯名称)> <$ARMRING_L>
#ACT
MOV N65 <$DC>
MOV M65 <$MAXDC>
MOV S$原始手镯 <$ARMRING_L>
AutoTakeOnItem <$STR(S$手镯名称)> 5
GOTO @战士替换手镯5
BREAK

[@战士替换手镯5]
#IF
LARGE <$MAXDC> M65
#ACT
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
LARGE <$DC> N65
#ACT
DELAYGOTO 1 @保存手镯数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始手镯)> 5
BREAK

;-------------------------------------------------

[@法师替换手镯]
#IF
CHECKUSEITEM 6
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$手镯名称)> 6
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
CHECKUSEITEM 5
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$手镯名称)> 5
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
EQUAL <$STR(S$手镯名称)> <$ARMRING_R>
EQUAL <$STR(S$手镯名称)> <$ARMRING_L>
#ACT
MOV N66 <$MC>
MOV M66 <$MAXMC>
MOV S$原始手镯 <$ARMRING_R>
AutoTakeOnItem <$STR(S$手镯名称)> 6
GOTO @法师替换手镯6
BREAK

#IF
NOT EQUAL <$STR(S$手镯名称)> <$ARMRING_R>
#ACT
MOV N66 <$MC>
MOV M66 <$MAXMC>
MOV S$原始手镯 <$ARMRING_R>
AutoTakeOnItem <$STR(S$手镯名称)> 6
GOTO @法师替换手镯6
BREAK

#IF
NOT EQUAL <$STR(S$手镯名称)> <$ARMRING_L>
#ACT
MOV N65 <$MC>
MOV M65 <$MAXMC>
MOV S$原始手镯 <$ARMRING_L>
AutoTakeOnItem <$STR(S$手镯名称)> 5
GOTO @法师替换手镯5
BREAK

[@法师替换手镯6]
#IF
LARGE <$MAXMC> M66
#ACT
AutoTakeOnItem <$STR(S$原始手镯)> 5
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
LARGE <$MC> N66
#ACT
AutoTakeOnItem <$STR(S$原始手镯)> 5
DELAYGOTO 1 @保存手镯数据6
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始手镯)> 6

#IF
NOT EQUAL <$STR(S$手镯名称)> <$ARMRING_L>
#ACT
MOV N65 <$MC>
MOV M65 <$MAXMC>
MOV S$原始手镯 <$ARMRING_L>
AutoTakeOnItem <$STR(S$手镯名称)> 5
GOTO @法师替换手镯5
BREAK

[@法师替换手镯5]
#IF
LARGE <$MAXMC> M65
#ACT
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
LARGE <$MC> N65
#ACT
DELAYGOTO 1 @保存手镯数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始手镯)> 5
BREAK

;-------------------------------------------------

[@道士替换手镯]
#IF
CHECKUSEITEM 6
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$手镯名称)> 6
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
CHECKUSEITEM 5
#ACT
#ELSEACT
AutoTakeOnItem <$STR(S$手镯名称)> 5
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
EQUAL <$STR(S$手镯名称)> <$ARMRING_R>
EQUAL <$STR(S$手镯名称)> <$ARMRING_L>
#ACT
MOV N66 <$SC>
MOV M66 <$MAXSC>
MOV S$原始手镯 <$ARMRING_R>
AutoTakeOnItem <$STR(S$手镯名称)> 6
GOTO @道士替换手镯6
BREAK

#IF
NOT EQUAL <$STR(S$手镯名称)> <$ARMRING_R>
#ACT
MOV N66 <$SC>
MOV M66 <$MAXSC>
MOV S$原始手镯 <$ARMRING_R>
AutoTakeOnItem <$STR(S$手镯名称)> 6
GOTO @道士替换手镯6
BREAK

#IF
NOT EQUAL <$STR(S$手镯名称)> <$ARMRING_L>
#ACT
MOV N65 <$SC>
MOV M65 <$MAXSC>
MOV S$原始手镯 <$ARMRING_L>
AutoTakeOnItem <$STR(S$手镯名称)> 5
GOTO @道士替换手镯5
BREAK

[@道士替换手镯6]
#IF
LARGE <$MAXSC> M66
#ACT
AutoTakeOnItem <$STR(S$原始手镯)> 5
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
LARGE <$SC> N66
#ACT
AutoTakeOnItem <$STR(S$原始手镯)> 5
DELAYGOTO 1 @保存手镯数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始手镯)> 6

#IF
NOT EQUAL <$STR(S$手镯名称)> <$ARMRING_L>
#ACT
MOV N65 <$SC>
MOV M65 <$MAXSC>
MOV S$原始手镯 <$ARMRING_L>
AutoTakeOnItem <$STR(S$手镯名称)> 5
GOTO @道士替换手镯5
BREAK

[@道士替换手镯5]
#IF
LARGE <$MAXSC> M65
#ACT
DELAYGOTO 1 @保存手镯数据
BREAK

#IF
LARGE <$SC> N65
#ACT
DELAYGOTO 1 @保存手镯数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始手镯)> 5
BREAK

;-------------------------------------------------


}
" },
      { @"假人穿戴\穿戴斗笠系列.txt", @"[@拾取斗笠触发]
{

#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$斗笠名称)>
#ACT
DELAYGOTO 100 @战士替换斗笠
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$斗笠名称)>
#ACT
;DELAYGOTO 100 @法师替换斗笠
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$斗笠名称)>
#ACT
;DELAYGOTO 100 @道士替换斗笠
BREAK
;-------------------------------------------------
[@战士替换斗笠]
#IF
CHECKUSEITEM 13
#ACT
MOV N73 <$DC>
MOV M73 <$MAXDC>
MOV S$原始斗笠 <$HAT>
AutoTakeOnItem <$STR(S$斗笠名称)> 13
#ELSEACT
AutoTakeOnItem <$STR(S$斗笠名称)> 13
DELAYGOTO 1 @保存斗笠数据
BREAK

#IF
LARGE <$MAXDC> M73
#ACT
DELAYGOTO 1 @保存斗笠数据
BREAK

#IF
LARGE <$DC> N73
#ACT
DELAYGOTO 1 @保存斗笠数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始斗笠)> 13

;-------------------------------------------------

[@法师替换斗笠]
#IF
CHECKUSEITEM 13
#ACT
MOV N73 <$MC>
MOV M73 <$MAXMC>
MOV S$原始斗笠 <$HAT>
AutoTakeOnItem <$STR(S$斗笠名称)> 13
#ELSEACT
AutoTakeOnItem <$STR(S$斗笠名称)> 13
DELAYGOTO 1 @保存斗笠数据
BREAK

#IF
LARGE <$MAXMC> M73
#ACT
DELAYGOTO 1 @保存斗笠数据
BREAK

#IF
LARGE <$MC> N73
#ACT
DELAYGOTO 1 @保存斗笠数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始斗笠)> 13

;-------------------------------------------------

[@道士替换斗笠]
#IF
CHECKUSEITEM 13
#ACT
MOV N73 <$SC>
MOV M73 <$MAXSC>
MOV S$原始斗笠 <$HAT>
AutoTakeOnItem <$STR(S$斗笠名称)> 13
#ELSEACT
AutoTakeOnItem <$STR(S$斗笠名称)> 13
DELAYGOTO 1 @保存斗笠数据
BREAK

#IF
LARGE <$MAXSC> M73
#ACT
DELAYGOTO 1 @保存斗笠数据
BREAK

#IF
LARGE <$SC> N73
#ACT
DELAYGOTO 1 @保存斗笠数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始斗笠)> 13


}
" },
      { @"假人穿戴\穿戴武器系列.txt", @"[@拾取武器触发]
{
#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$武器名称)>
#ACT
DELAYGOTO 500 @战士替换武器
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$武器名称)>
#ACT
;DELAYGOTO 500 @法师替换武器
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$武器名称)>
#ACT
;DELAYGOTO 500 @道士替换武器
BREAK
;-------------------------------------------------
[@战士替换武器]
#IF
CHECKUSEITEM 1
#ACT
MOV N61 <$DC>
MOV M61 <$MAXDC>
MOV S$原始武器 <$WEAPON>
AutoTakeOnItem <$STR(S$武器名称)> 1
#ELSEACT
AutoTakeOnItem <$STR(S$武器名称)> 1
DELAYGOTO 1 @保存武器数据
BREAK

#IF
LARGE <$MAXDC> M61
#ACT
DELAYGOTO 1 @保存武器数据
BREAK

#IF
LARGE <$DC> N61
#ACT
DELAYGOTO 1 @保存武器数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始武器)> 1

;-------------------------------------------------

[@法师替换武器]
#IF
CHECKUSEITEM 1
#ACT
MOV N61 <$MC>
MOV M61 <$MAXMC>
MOV S$原始武器 <$WEAPON>
AutoTakeOnItem <$STR(S$武器名称)> 1
#ELSEACT
AutoTakeOnItem <$STR(S$武器名称)> 1
DELAYGOTO 1 @保存武器数据
BREAK

#IF
LARGE <$MAXMC> M61
#ACT
DELAYGOTO 1 @保存武器数据
BREAK

#IF
LARGE <$MC> N61
#ACT
DELAYGOTO 1 @保存武器数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始武器)> 1
BREAK

;-------------------------------------------------

[@道士替换武器]
#IF
CHECKUSEITEM 1
#ACT
MOV N61 <$SC>
MOV M61 <$MAXSC>
MOV S$原始武器 <$WEAPON>
AutoTakeOnItem <$STR(S$武器名称)> 1
#ELSEACT
AutoTakeOnItem <$STR(S$武器名称)> 1
DELAYGOTO 1 @保存武器数据
BREAK

#IF
LARGE <$MAXSC> M61
#ACT
DELAYGOTO 1 @保存武器数据
BREAK

#IF
LARGE <$SC> N61
#ACT
DELAYGOTO 1 @保存武器数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始武器)> 1
BREAK


}
" },
      { @"假人穿戴\穿戴毒符系列.txt", @"[@拾取毒符触发]
{

#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$毒符名称)>
#ACT
DELAYGOTO 100 @战士替换毒符
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$毒符名称)>
#ACT
;DELAYGOTO 100 @法师替换毒符
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$毒符名称)>
#ACT
;DELAYGOTO 100 @道士替换毒符
BREAK
;-------------------------------------------------
[@战士替换毒符]
#IF
CHECKUSEITEM 9
#ACT
MOV N69 <$DC>
MOV M69 <$MAXDC>
MOV S$原始毒符 <$BUJUK>
AutoTakeOnItem <$STR(S$毒符名称)> 9
#ELSEACT
AutoTakeOnItem <$STR(S$毒符名称)> 9
DELAYGOTO 1 @保存毒符数据
BREAK

#IF
LARGE <$MAXDC> M69
#ACT
DELAYGOTO 1 @保存毒符数据
BREAK

#IF
LARGE <$DC> N69
#ACT
DELAYGOTO 1 @保存毒符数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始毒符)> 9

;-------------------------------------------------

[@法师替换毒符]
#IF
CHECKUSEITEM 9
#ACT
MOV N69 <$MC>
MOV M69 <$MAXMC>
MOV S$原始毒符 <$BUJUK>
AutoTakeOnItem <$STR(S$毒符名称)> 9
#ELSEACT
AutoTakeOnItem <$STR(S$毒符名称)> 9
DELAYGOTO 1 @保存毒符数据
BREAK

#IF
LARGE <$MAXMC> M69
#ACT
DELAYGOTO 1 @保存毒符数据
BREAK

#IF
LARGE <$MC> N69
#ACT
DELAYGOTO 1 @保存毒符数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始毒符)> 9

;-------------------------------------------------

[@道士替换毒符]
#IF
CHECKUSEITEM 9
#ACT
MOV N69 <$SC>
MOV M69 <$MAXSC>
MOV S$原始毒符 <$BUJUK>
AutoTakeOnItem <$STR(S$毒符名称)> 9
#ELSEACT
AutoTakeOnItem <$STR(S$毒符名称)> 9
DELAYGOTO 1 @保存毒符数据
BREAK

#IF
LARGE <$MAXSC> M69
#ACT
DELAYGOTO 1 @保存毒符数据
BREAK

#IF
LARGE <$SC> N69
#ACT
DELAYGOTO 1 @保存毒符数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始毒符)> 9

}
" },
      { @"假人穿戴\穿戴盾牌系列.txt", @"[@拾取盾牌触发]
{

#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$盾牌名称)>
#ACT
DELAYGOTO 100 @战士替换盾牌
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$盾牌名称)>
#ACT
;DELAYGOTO 100 @法师替换盾牌
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$盾牌名称)>
#ACT
;DELAYGOTO 100 @道士替换盾牌
BREAK
;-------------------------------------------------
[@战士替换盾牌]
#IF
CHECKUSEITEM 16
#ACT
MOV N76 <$DC>
MOV M76 <$MAXDC>
MOV S$原始盾牌 <$SHIELD>
AutoTakeOnItem <$STR(S$盾牌名称)> 16
#ELSEACT
AutoTakeOnItem <$STR(S$盾牌名称)> 16
DELAYGOTO 1 @保存盾牌数据
BREAK

#IF
LARGE <$MAXDC> M76
#ACT
DELAYGOTO 1 @保存盾牌数据
BREAK

#IF
LARGE <$DC> N76
#ACT
DELAYGOTO 1 @保存盾牌数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始盾牌)> 16

;-------------------------------------------------

[@法师替换盾牌]
#IF
CHECKUSEITEM 16
#ACT
MOV N76 <$MC>
MOV M76 <$MAXMC>
MOV S$原始盾牌 <$SHIELD>
AutoTakeOnItem <$STR(S$盾牌名称)> 16
#ELSEACT
AutoTakeOnItem <$STR(S$盾牌名称)> 16
DELAYGOTO 1 @保存盾牌数据
BREAK

#IF
LARGE <$MAXMC> M76
#ACT
DELAYGOTO 1 @保存盾牌数据
BREAK

#IF
LARGE <$MC> N76
#ACT
DELAYGOTO 1 @保存盾牌数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始盾牌)> 16

;-------------------------------------------------

[@道士替换盾牌]
#IF
CHECKUSEITEM 16
#ACT
MOV N76 <$SC>
MOV M76 <$MAXSC>
MOV S$原始盾牌 <$SHIELD>
AutoTakeOnItem <$STR(S$盾牌名称)> 16
#ELSEACT
AutoTakeOnItem <$STR(S$盾牌名称)> 16
DELAYGOTO 1 @保存盾牌数据
BREAK

#IF
LARGE <$MAXSC> M76
#ACT
DELAYGOTO 1 @保存盾牌数据
BREAK

#IF
LARGE <$SC> N76
#ACT
DELAYGOTO 1 @保存盾牌数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始盾牌)> 16


}
" },
      { @"假人穿戴\穿戴腰带系列.txt", @"[@拾取腰带触发]
{

#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$腰带名称)>
#ACT
DELAYGOTO 100 @战士替换腰带
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$腰带名称)>
#ACT
;DELAYGOTO 100 @法师替换腰带
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$腰带名称)>
#ACT
;DELAYGOTO 100 @道士替换腰带
BREAK
;-------------------------------------------------
[@战士替换腰带]
#IF
CHECKUSEITEM 10
#ACT
MOV N70 <$DC>
MOV M70 <$MAXDC>
MOV S$原始腰带 <$BELT>
AutoTakeOnItem <$STR(S$腰带名称)> 10
#ELSEACT
AutoTakeOnItem <$STR(S$腰带名称)> 10
DELAYGOTO 1 @保存腰带数据
BREAK

#IF
LARGE <$MAXDC> M70
#ACT
DELAYGOTO 1 @保存腰带数据
BREAK

#IF
LARGE <$DC> N70
#ACT
DELAYGOTO 1 @保存腰带数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始腰带)> 10

;-------------------------------------------------

[@法师替换腰带]
#IF
CHECKUSEITEM 10
#ACT
MOV N70 <$MC>
MOV M70 <$MAXMC>
MOV S$原始腰带 <$BELT>
AutoTakeOnItem <$STR(S$腰带名称)> 10
#ELSEACT
AutoTakeOnItem <$STR(S$腰带名称)> 10
DELAYGOTO 1 @保存腰带数据
BREAK

#IF
LARGE <$MAXMC> M70
#ACT
DELAYGOTO 1 @保存腰带数据
BREAK

#IF
LARGE <$MC> N70
#ACT
DELAYGOTO 1 @保存腰带数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始腰带)> 10

;-------------------------------------------------

[@道士替换腰带]
#IF
CHECKUSEITEM 10
#ACT
MOV N70 <$SC>
MOV M70 <$MAXSC>
MOV S$原始腰带 <$BELT>
AutoTakeOnItem <$STR(S$腰带名称)> 10
#ELSEACT
AutoTakeOnItem <$STR(S$腰带名称)> 10
DELAYGOTO 1 @保存腰带数据
BREAK

#IF
LARGE <$MAXSC> M70
#ACT
DELAYGOTO 1 @保存腰带数据
BREAK

#IF
LARGE <$SC> N70
#ACT
DELAYGOTO 1 @保存腰带数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始腰带)> 10



}
" },
      { @"假人穿戴\穿戴衣服系列.txt", @"[@拾取衣服触发]
{

#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$衣服名称)>
#ACT
DELAYGOTO 500 @战士替换衣服
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$衣服名称)>
#ACT
;DELAYGOTO 500 @法师替换衣服
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$衣服名称)>
#ACT
;DELAYGOTO 500 @道士替换衣服
BREAK
;-------------------------------------------------
[@战士替换衣服]
#IF
CHECKUSEITEM 0
#ACT
MOV N60 <$DC>
MOV M60 <$MAXDC>
MOV D60 <$MAXAC>
MOV S$原始衣服 <$DRESS>
AutoTakeOnItem <$STR(S$衣服名称)> 0
#ELSEACT
AutoTakeOnItem <$STR(S$衣服名称)> 0
DELAYGOTO 1 @保存衣服数据
BREAK

#IF
LARGE <$MAXDC> M60
#ACT
DELAYGOTO 1 @保存衣服数据
BREAK

#IF
LARGE <$DC> N60
#ACT
DELAYGOTO 1 @保存衣服数据
BREAK

#IF
LARGE <$MAXAC> D60
#ACT
DELAYGOTO 1 @保存衣服数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始衣服)> 0
BREAK

;-------------------------------------------------

[@法师替换衣服]
#IF
CHECKUSEITEM 0
#ACT
MOV N60 <$MC>
MOV M60 <$MAXMC>
MOV D60 <$MAXAC>
MOV S$原始衣服 <$DRESS>
AutoTakeOnItem <$STR(S$衣服名称)> 0
#ELSEACT
AutoTakeOnItem <$STR(S$衣服名称)> 0
DELAYGOTO 1 @保存衣服数据
BREAK

#IF
LARGE <$MAXMC> M60
#ACT
DELAYGOTO 1 @保存衣服数据
BREAK

#IF
LARGE <$MC> N60
#ACT
DELAYGOTO 1 @保存衣服数据
BREAK

#IF
LARGE <$MAXAC> D60
#ACT
DELAYGOTO 1 @保存衣服数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始衣服)> 0

;-------------------------------------------------

[@道士替换衣服]
#IF
CHECKUSEITEM 0
#ACT
MOV N60 <$SC>
MOV M60 <$MAXSC>
MOV D60 <$MAXAC>
MOV S$原始衣服 <$DRESS>
AutoTakeOnItem <$STR(S$衣服名称)> 0
#ELSEACT
AutoTakeOnItem <$STR(S$衣服名称)> 0
DELAYGOTO 1 @保存衣服数据
BREAK

#IF
LARGE <$MAXSC> M60
#ACT
DELAYGOTO 1 @保存衣服数据
BREAK

#IF
LARGE <$SC> N60
#ACT
DELAYGOTO 1 @保存衣服数据
BREAK

#IF
LARGE <$MAXAC> D60
#ACT
DELAYGOTO 1 @保存衣服数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始衣服)> 0

;-------------------------------------------------


}
" },
      { @"假人穿戴\穿戴靴子系列.txt", @"[@拾取靴子触发]
{

#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$靴子名称)>
#ACT
DELAYGOTO 100 @战士替换靴子
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$靴子名称)>
#ACT
;DELAYGOTO 100 @法师替换靴子
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$靴子名称)>
#ACT
;DELAYGOTO 100 @道士替换靴子
BREAK
;-------------------------------------------------
[@战士替换靴子]
#IF
CHECKUSEITEM 11
#ACT
MOV N71 <$DC>
MOV M71 <$MAXDC>
MOV S$原始靴子 <$BOOTS>
AutoTakeOnItem <$STR(S$靴子名称)> 11
#ELSEACT
AutoTakeOnItem <$STR(S$靴子名称)> 11
DELAYGOTO 1 @保存靴子数据
BREAK

#IF
LARGE <$MAXDC> M71
#ACT
DELAYGOTO 1 @保存靴子数据
BREAK

#IF
LARGE <$DC> N71
#ACT
DELAYGOTO 1 @保存靴子数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始靴子)> 11

;-------------------------------------------------

[@法师替换靴子]
#IF
CHECKUSEITEM 11
#ACT
MOV N71 <$MC>
MOV M71 <$MAXMC>
MOV S$原始靴子 <$BOOTS>
AutoTakeOnItem <$STR(S$靴子名称)> 11
#ELSEACT
AutoTakeOnItem <$STR(S$靴子名称)> 11
DELAYGOTO 1 @保存靴子数据
BREAK

#IF
LARGE <$MAXMC> M71
#ACT
DELAYGOTO 1 @保存靴子数据
BREAK

#IF
LARGE <$MC> N71
#ACT
DELAYGOTO 1 @保存靴子数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始靴子)> 11

;-------------------------------------------------

[@道士替换靴子]
#IF
CHECKUSEITEM 11
#ACT
MOV N71 <$SC>
MOV M71 <$MAXSC>
MOV S$原始靴子 <$BOOTS>
AutoTakeOnItem <$STR(S$靴子名称)> 11
#ELSEACT
AutoTakeOnItem <$STR(S$靴子名称)> 11
DELAYGOTO 1 @保存靴子数据
BREAK

#IF
LARGE <$MAXSC> M71
#ACT
DELAYGOTO 1 @保存靴子数据
BREAK

#IF
LARGE <$SC> N71
#ACT
DELAYGOTO 1 @保存靴子数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始靴子)> 11


}
" },
      { @"假人穿戴\穿戴项链系列.txt", @"[@拾取项链触发]
{

#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$项链名称)>
#ACT
DELAYGOTO 100 @战士替换项链
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$项链名称)>
#ACT
;DELAYGOTO 100 @法师替换项链
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$项链名称)>
#ACT
;DELAYGOTO 100 @道士替换项链
BREAK
;-------------------------------------------------
[@战士替换项链]
#IF
CHECKUSEITEM 3
#ACT
MOV N63 <$DC>
MOV M63 <$MAXDC>
MOV S$原始项链 <$NECKLACE>
AutoTakeOnItem <$STR(S$项链名称)> 3
#ELSEACT
AutoTakeOnItem <$STR(S$项链名称)> 3
DELAYGOTO 1 @保存项链数据
BREAK

#IF
LARGE <$MAXDC> M63
#ACT
DELAYGOTO 1 @保存项链数据
BREAK

#IF
LARGE <$DC> N63
#ACT
DELAYGOTO 1 @保存项链数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始项链)> 3

;-------------------------------------------------

[@法师替换项链]
#IF
CHECKUSEITEM 3
#ACT
MOV N63 <$MC>
MOV M63 <$MAXMC>
MOV S$原始项链 <$NECKLACE>
AutoTakeOnItem <$STR(S$项链名称)> 3
#ELSEACT
AutoTakeOnItem <$STR(S$项链名称)> 3
DELAYGOTO 1 @保存项链数据
BREAK

#IF
LARGE <$MAXMC> M63
#ACT
DELAYGOTO 1 @保存项链数据
BREAK

#IF
LARGE <$MC> N63
#ACT
DELAYGOTO 1 @保存项链数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始项链)> 3
BREAK
;-------------------------------------------------

[@道士替换项链]
#IF
CHECKUSEITEM 3
#ACT
MOV N63 <$SC>
MOV M63 <$MAXSC>
MOV S$原始项链 <$NECKLACE>
AutoTakeOnItem <$STR(S$项链名称)> 3
#ELSEACT
AutoTakeOnItem <$STR(S$项链名称)> 3
DELAYGOTO 1 @保存项链数据
BREAK

#IF
LARGE <$MAXSC> M63
#ACT
DELAYGOTO 1 @保存项链数据
BREAK

#IF
LARGE <$SC> N63
#ACT
DELAYGOTO 1 @保存项链数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始项链)> 3
BREAK
;-------------------------------------------------

}
" },
      { @"假人穿戴\穿戴马牌系列.txt", @"[@拾取马牌触发]
{

#IF
CHECKJOB warrior
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\战士佩戴列表.txt <$STR(S$马牌名称)>
#ACT
DELAYGOTO 100 @战士替换马牌
BREAK

#IF
CHECKJOB wizard
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\法师佩戴列表.txt <$STR(S$马牌名称)>
#ACT
;DELAYGOTO 100 @法师替换马牌
BREAK

#IF
CHECKJOB taoist
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\道士佩戴列表.txt <$STR(S$马牌名称)>
#ACT
;DELAYGOTO 100 @道士替换马牌
BREAK
;-------------------------------------------------
[@战士替换马牌]
#IF
CHECKUSEITEM 15
#ACT
MOV N74 <$DC>
MOV M74 <$MAXDC>
MOV S$原始马牌 <$HORSE>
AutoTakeOnItem <$STR(S$马牌名称)> 15
#ELSEACT
AutoTakeOnItem <$STR(S$马牌名称)> 15
DELAYGOTO 1 @保存马牌数据
BREAK

#IF
LARGE <$MAXDC> M74
#ACT
DELAYGOTO 1 @保存马牌数据
BREAK

#IF
LARGE <$DC> N74
#ACT
DELAYGOTO 1 @保存马牌数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始马牌)> 15

;-------------------------------------------------

[@法师替换马牌]
#IF
CHECKUSEITEM 15
#ACT
MOV N74 <$MC>
MOV M74 <$MAXMC>
MOV S$原始马牌 <$HORSE>
AutoTakeOnItem <$STR(S$马牌名称)> 15
#ELSEACT
AutoTakeOnItem <$STR(S$马牌名称)> 15
DELAYGOTO 1 @保存马牌数据
BREAK

#IF
LARGE <$MAXMC> M74
#ACT
DELAYGOTO 1 @保存马牌数据
BREAK

#IF
LARGE <$MC> N74
#ACT
DELAYGOTO 1 @保存马牌数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始马牌)> 15

;-------------------------------------------------

[@道士替换马牌]
#IF
CHECKUSEITEM 15
#ACT
MOV N74 <$SC>
MOV M74 <$MAXSC>
MOV S$原始马牌 <$HORSE>
AutoTakeOnItem <$STR(S$马牌名称)> 15
#ELSEACT
AutoTakeOnItem <$STR(S$马牌名称)> 15
DELAYGOTO 1 @保存马牌数据
BREAK

#IF
LARGE <$MAXSC> M74
#ACT
DELAYGOTO 1 @保存马牌数据
BREAK

#IF
LARGE <$SC> N74
#ACT
DELAYGOTO 1 @保存马牌数据
BREAK

#ELSEACT
AutoTakeOnItem <$STR(S$原始马牌)> 15


}
" },
      { @"假人穿戴\道士佩戴列表.txt", @"圣战项链
圣战手镯
圣战戒指
圣战腰带
圣战靴子
圣战项链★
圣战手镯★
圣战戒指★
圣战腰带★
圣战靴子★
圣战项链★★
圣战手镯★★
圣战戒指★★
圣战腰带★★
圣战靴子★★
圣战项链★★★
圣战手镯★★★
圣战戒指★★★
圣战腰带★★★
圣战靴子★★★
屠龙
天魔神甲
圣战宝甲
屠龙★
天魔神甲★
圣战宝甲★
屠龙★★
天魔神甲★★
圣战宝甲★★
屠龙★★★
天魔神甲★★★
圣战宝甲★★★
热血战刃
热血战甲
热血战衣
热血战链
热血战镯
热血战戒
热血战带
热血战靴" },
      { @"自定义功能\假人充值.txt", @"[@开始充值A]
{

#IF
Random 40
check [__RECHARGE_FLAG__] 0
#ACT
GAMEGIRD + 100000
GAMEPOINT + 1000
SET [__RECHARGE_FLAG__] 1
INC G__RECHARGE_GVAR__ 1
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得银两100000,如果您也想获得,请赶快充值吧!
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得金钻1000,如果您也想获得,请赶快充值吧!
BREAK


#IF
Random 30
check [__RECHARGE_FLAG__] 0
#ACT
GAMEGIRD + 50000
GAMEPOINT + 500
SET [__RECHARGE_FLAG__] 1
INC G__RECHARGE_GVAR__ 1
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得银两50000,如果您也想获得,请赶快充值吧!
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得金钻500,如果您也想获得,请赶快充值吧!
BREAK


#IF
Random 20
check [__RECHARGE_FLAG__] 0
#ACT
GAMEGIRD + 30000
GAMEPOINT + 300
SET [__RECHARGE_FLAG__] 1
INC G__RECHARGE_GVAR__ 1
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得银两30000,如果您也想获得,请赶快充值吧!
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得金钻300,如果您也想获得,请赶快充值吧!
BREAK


#IF
Random 15
check [__RECHARGE_FLAG__] 0
#ACT
GAMEGIRD + 20000
GAMEPOINT + 200
CreditPoint + 200
SET [__RECHARGE_FLAG__] 1
INC G__RECHARGE_GVAR__ 1
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得银两20000,如果您也想获得,请赶快充值吧!
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得金钻200,如果您也想获得,请赶快充值吧!
BREAK


#IF
Random 10
check [__RECHARGE_FLAG__] 0
#ACT
GAMEGIRD + 10000
GAMEPOINT + 100
SET [__RECHARGE_FLAG__] 1
INC G__RECHARGE_GVAR__ 1
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得银两10000,如果您也想获得,请赶快充值吧!
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得金钻100,如果您也想获得,请赶快充值吧!
BREAK

#IF
Random 5
check [__RECHARGE_FLAG__] 0
#ACT
GAMEGIRD + 5000
GAMEPOINT + 50
SET [__RECHARGE_FLAG__] 1
INC G__RECHARGE_GVAR__ 1
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得银两5000,如果您也想获得,请赶快充值吧!
SENDMSG 1 ★[%s]:恭喜玩家<$USERNAME>通过在线充值获得金钻50,如果您也想获得,请赶快充值吧!
BREAK


}
" },
      { @"自定义功能\捡取触发.txt", @"[@自动换装]
{
#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\武器.txt <$CURRTEMNAME>
#ACT
MOV S$武器名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴武器系列.txt] @拾取武器触发
BREAK

#IF
gender man
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\盔甲.txt <$CURRTEMNAME>
#ACT
MOV S$衣服名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴衣服系列.txt] @拾取衣服触发
BREAK


#IF
gender Woman
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\盔甲女.txt <$CURRTEMNAME>
#ACT
MOV S$衣服名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴衣服系列.txt] @拾取衣服触发
BREAK



#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\头盔.txt <$CURRTEMNAME>
#ACT
MOV S$头盔名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴头盔系列.txt] @拾取头盔触发
BREAK

#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\勋章.txt <$CURRTEMNAME>
#ACT
MOV S$勋章名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴勋章系列.txt] @拾取勋章触发
BREAK

#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\项链.txt <$CURRTEMNAME>
#ACT
MOV S$项链名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴项链系列.txt] @拾取项链触发
BREAK

#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\手镯.txt <$CURRTEMNAME>
#ACT
MOV S$手镯名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴手镯系列.txt] @拾取手镯触发
BREAK

#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\戒指.txt <$CURRTEMNAME>
#ACT
MOV S$戒指名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴戒指系列.txt] @拾取戒指触发
BREAK

#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\腰带.txt <$CURRTEMNAME>
#ACT
MOV S$腰带名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴腰带系列.txt] @拾取腰带触发
BREAK

#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\靴子.txt <$CURRTEMNAME>
#ACT
MOV S$靴子名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴靴子系列.txt] @拾取靴子触发
BREAK


#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\马牌.txt <$CURRTEMNAME>
#ACT
MOV S$马牌名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴马牌系列.txt] @拾取马牌触发
BREAK


#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\毒符.txt <$CURRTEMNAME>
#ACT
MOV S$毒符名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴毒符系列.txt] @拾取毒符触发
BREAK


#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\宝石.txt <$CURRTEMNAME>
#ACT
MOV S$宝石名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴宝石系列.txt] @拾取宝石触发
BREAK


#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\军鼓.txt <$CURRTEMNAME>
#ACT
MOV S$军鼓名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴军鼓系列.txt] @拾取军鼓触发
BREAK



#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\斗笠.txt <$CURRTEMNAME>
#ACT
MOV S$斗笠名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴斗笠系列.txt] @拾取斗笠触发
BREAK


#IF
CHECKTEXTLIST ..\QuestDiary\假人控制台\假人穿戴\穿戴列表\盾牌.txt <$CURRTEMNAME>
#ACT
MOV S$盾牌名称 <$CURRTEMNAME>
#CALL [\假人控制台\假人穿戴\穿戴盾牌系列.txt] @拾取盾牌触发
BREAK

#if
equal <$CURRTEMSTDMODE> 66
#act
AutoTakeOnItem <$CURRTEMNAME> 17
break
#if
equal <$CURRTEMSTDMODE> 100
#act
AutoTakeOnItem <$CURRTEMNAME> 30
break
#if
equal <$CURRTEMSTDMODE> 101
#act
AutoTakeOnItem <$CURRTEMNAME> 31
break
#if
equal <$CURRTEMSTDMODE> 102
#act
AutoTakeOnItem <$CURRTEMNAME> 32
break
#if
equal <$CURRTEMSTDMODE> 103
#act
AutoTakeOnItem <$CURRTEMNAME> 33
break
#if
equal <$CURRTEMSTDMODE> 104
#act
AutoTakeOnItem <$CURRTEMNAME> 34
break
#if
equal <$CURRTEMSTDMODE> 105
#act
AutoTakeOnItem <$CURRTEMNAME> 35
break
#if
equal <$CURRTEMSTDMODE> 106
#act
AutoTakeOnItem <$CURRTEMNAME> 36
break
#if
equal <$CURRTEMSTDMODE> 107
#act
AutoTakeOnItem <$CURRTEMNAME> 37
break
#if
equal <$CURRTEMSTDMODE> 108
#act
AutoTakeOnItem <$CURRTEMNAME> 38
break
#if
equal <$CURRTEMSTDMODE> 109
#act
AutoTakeOnItem <$CURRTEMNAME> 39
break
#if
equal <$CURRTEMSTDMODE> 110
#act
AutoTakeOnItem <$CURRTEMNAME> 40
break
#if
equal <$CURRTEMSTDMODE> 111
#act
AutoTakeOnItem <$CURRTEMNAME> 41
break





}" },
    };
    public static readonly string[] DefaultSkills = new string[] { @"大火球", @"施毒术", @"攻杀剑术", @"抗拒火环", @"地狱火", @"疾光电影", @"雷电术", @"刺杀剑术", @"灵魂火符", @"幽灵盾", @"神圣战甲术", @"困魔咒", @"召唤神兽", @"隐身术", @"集体隐身术", @"诱惑之光", @"瞬息移动", @"火墙", @"爆裂火焰", @"地狱雷光", @"半月弯刀", @"烈火剑法", @"野蛮冲撞", @"群体治愈术" };
    public static readonly string[] DefaultChat = new string[] { @"今天运气不错，刚打了一件好装备！", @"有没有人一起下地图打宝？", @"听说土城有人摆摊，去看看。", @"这服爆率还行，慢慢玩。", @"谁来帮我看下这个装备值不值钱？", @"刚上线，先四处转转。" };
  }
}