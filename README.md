# 单星球（可定制）— SoloAquaticMod

《缺氧》（Oxygen Not Included）本地 Mod：只保留一颗起始星球和太空中的资源/遗物点，没有其他星球；并可在游戏内的 Mods → 选项 中配置：

- **起始星球类型**（开局前选择）：小汪洋星（水生 DLC5）/ 类地星 / 森林星 / 沼泽星 / 谷神星（冰霜 DLC2）/ 史前星（史前 DLC4）
- 地图大小：默认使用所选星球原本大小（大多为 160×274），可自定义 128×192 ～ 384×448；**地图越小，额外生态和泉越难放下**
- **逐项数量**：每种泉/火山可单独设置生成份数；默认全部为 0，即不额外添加，完全保留星球原生随机规则
- **候选选择器（带缩略图，可多选并逐项调数量）**：
  - 泉 / 火山候选：33 种，包括储油石（天然油藏，油井需自建）、DLC2 地热设施（1 控制器 + 3 喷口）、DLC5 潮汐泉/热气裂缝/污染浓盐泉，以及铜/金/铁/铝/钴/钨/铌火山等
  - 地形生态：22 种，包括森林、海洋、丛林、油质、辐射、废土、火山、海牛、铌质，以及 DLC2/DLC4/DLC5 的冰窟、糖木林、史前花园、海藻林、礁石、深渊等
  - 植物：23 种野生植物（含小吃芽、水草、释气草、虫果树、糖心树、羽叶果薯等）
  - 动物：28 种野生动物（含洁净飞鱼、释气海牛、电弧蛞蝓、甜素甲虫、辐射蜂、狐鹿、绒犸兔等）
  - 每个候选都带缩略图；泉/火山用 −/＋ 设置生成份数，植物/动物用 −/＋ 设置密度倍率
  - 支持「全选 / 全不选」
- 所有选中物种还有一个总密度百分比；单个物种倍率会再乘上去

## 直接下载使用（推荐）

仓库里的 **`dist/SoloAquaticMod/` 是完整运行时目录**，已经包含：

- `SoloAquaticMod.dll`（编译好的 Mod 主程序）
- `PLib.dll`（运行时依赖）
- `mod.yaml`、`mod_info.yaml`
- `thumbnails/`（111 张候选图标）
- `worldgen/`（星群与星球定义）

使用方法：

1. 下载/克隆本仓库。
2. 把 `dist/SoloAquaticMod` 整个文件夹复制到：
   ```
   %USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Local\SoloAquaticMod
   ```
   确保 `SoloAquaticMod.dll`、`mod.yaml` 直接位于该文件夹内，不要再套一层目录。
3. 启动游戏 → 模组 → 启用「单星球（可定制）」。
4. 主菜单 → 新游戏 → 选择「单星球（星球可定制）」。

`config.json` 没有放进仓库，它是每个玩家自己的选项存档；第一次进入模组选项后会自动生成。

仓库目录结构：

```
SoloAquaticMod/
├─ src/                          # C# 源码
├─ mod/                          # worldgen / 缩略图 / mod.yaml 源文件
├─ lib/PLib.dll                  # 编译时引用的 PLib
├─ dist/SoloAquaticMod/          # 直接可用的完整 Mod 目录
├─ build.ps1                     # 编译并刷新 dist
├─ install.ps1                   # 把 dist 复制到本地 Mod 目录
├─ SoloAquaticMod.csproj
└─ README.md
```

## 安装位置

安装后的目录结构如下（`dist/SoloAquaticMod` 就是这一套）：

```
%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\Local\SoloAquaticMod\
├─ SoloAquaticMod.dll
├─ PLib.dll
├─ mod.yaml
├─ mod_info.yaml
├─ config.json              # 游戏内选项保存的配置（运行时生成）
├─ thumbnails\              # 候选选择器缩略图（111 张，基于两个 ONI 数据库项目的素材）
└─ worldgen\
   ├─ clusters\SoloAquaticCluster.yaml
   └─ worlds\SoloAquaticWorld.yaml
```

## 使用方式

1. 启动游戏（通过 Steam，启用了全部 DLC）。
2. 主菜单 → 新游戏，在星群/小行星列表中选择 **单星球（星球可定制）**。
3. 需要调整设置时：主菜单 → 模组 → 找到「单星球（可定制）」→ 选项。先选起始星球和地图，再选泉/火山、生态、植物、动物。
   - 选项只对**新开存档**生效；改完后重新开新局。
4. 该星群只有起始星球的位置；太空资源点（金属/气体/有机质/放射性等星际资源点、遗物点、时空裂缝等）仍会生成。
5. 为保证单星球稳定，星群禁用了“故事特质（Story Traits）”，去掉了原版跨星球传送门（Warp POI）的出现规则。

## 各起始星球的默认生态

这是各起始星球**原版自带**的生态/子世界，不包含你在选项里额外添加的生态：

| 起始星球 | 默认生态 |
| --- | --- |
| 小汪洋星 | 海滩（起始）、礁石、海藻林、深渊、海洋（深冷泥浆）、锈蚀、森林、放射性；外层为太空 |
| 类地星 | 砂岩（起始）、沼泽（BoggyMarsh）、毒沼丛林（含湿热丛林变种）、废土、冰泥冻原、贫瘠/煤炭花岗岩、岩浆核心；外层为太空 |
| 森林星 | 森林（起始）、锈蚀、冰泥冻原、毒沼丛林（含气体丛林变种）、废土、贫瘠/煤炭花岗岩、岩浆核心；外层为太空 |
| 沼泽星 | 沼泽（起始）、废土、毒沼丛林（含气体丛林变种）、冰泥冻原、贫瘠/煤炭花岗岩、小型岩浆核心；外层为太空 |
| 谷神星 | 冰窟（起始）、胡萝卜矿场、糖木林、冰海、冻锈、冰原、温热森林、废土、大型岩浆核心；外层为太空 |
| 史前星 | 史前花园（起始）、史前猛禽、史前湿地、海洋、温热锈蚀、放射性（含铀矿场）、岩浆核心；外层为太空 |

其中类地/森林/沼泽/谷神星/史前星的「贫瘠/表面/岩浆核心」属于星球边界或核心层，不作为可选的普通生态；小汪洋星的礁石/海藻林/深渊本身也是 aquatic DLC 的原生生态。

## 实现说明

- **世界/星群数据**：`worldgen/` 下自定义 `SoloAquaticWorld`（复制并改写自 DLC5 的 `AquaticSpacedOutAsteroid`：去掉子世界 Mixing 占位规则、跨星球传送门 POI 规则，并预声明可选地形子世界）和 `SoloAquaticCluster`（仅 1 个 StartWorld 放置，沿用 Aquatic 星群的太空 POI 表）。
- **起始星球切换**：`Worlds.GetWorldData` Harmony 前缀在识别到本星群的起始世界时，按选项返回对应原版起始世界（类地/森林/沼泽/谷神星/史前）；随后 `MutatedWorldData` 补丁再对选中的世界应用单星球修改。
- **DLL 逻辑**：
  - `SoloWorldPatches.cs`：Harmony 补丁在 `MutatedWorldData` 构造完成后（只针对本星群）应用地图大小、额外模板规则、地形子世界权重与生态/物种标签；对替换后的原版起始世界清理跨星球传送门规则；在 `Db.Initialize` 注册中文名称；在 `ColonyDestinationSelectScreen.LaunchClicked` 前重新读取 `config.json`；并修复 PLib 4.13 在较新 TextMeshPro 下 `TMPro.FaceInfo` 缺失导致的选项界面崩溃。
  - `SoloWorldTweaks.cs`：具体的地图/泉/地形/动植物注入逻辑。
  - `SoloPlanetOptions.cs`：PLib Options 配置模型（`config.json`）。
- **PLib**：使用游戏内已安装的 Peter Han PLib 4.13.0.0（随 Mod 附带一份副本）。
- **缩略图**：候选图标来自两个 ONI 数据库项目；`SoloPickerOptions.cs` 用 PLib 的按钮网格/单选框实现候选界面，不再使用复选框+滚动条。

## 重新编译 / 安装

需要 .NET SDK，以及《缺氧》的 Managed 目录。默认使用
`D:\Games\Steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\Managed\`；
如果游戏装在别处，可以覆盖 `GameManagedDir`。

```powershell
# 编译并自动刷新 dist\SoloAquaticMod
.\build.ps1

# 或指定游戏目录
.\build.ps1 -GameManagedDir "D:\Steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\Managed\"

# 编译后复制到本地 Mod 目录
.\install.ps1
```

修改 `src/`、`worldgen`、`mod.yaml` 或缩略图后，重新执行 `build.ps1` 即可把最新内容同步到 `dist`。

## 已知说明 / 注意

- 只在**新开存档**时生效；已有存档的地形已经生成，无法转换。
- 额外泉/火山按「份数」使用 `TryOne` 尝试放置，空间不足或模板拥挤时会自动跳过，不会导致世界生成失败（份数不是 100% 保证全部放下）。默认不选任何额外泉时，星球原生规则不变。
- DLC2 地热设施每 1 份会尝试生成 1 个地热控制器与 3 个地热喷口，最多 3 份；控制器体积较大，小地图上可能放不下，此时喷口没有热源输入。
- **地图大小与可添加生态的关系**：ONI 世界生成用有限数量的 Voronoi 区块铺地图，地图面积越小，可分配的区块和生态数量越少。原版保底 POI 与 `minCount` 子世界在过小的地图上甚至可能直接导致世界生成失败；因此本 Mod 的额外生态采用「加权、非保底」方式：地图够大时会出现，太小则可能被跳过。选很多生态/泉时建议使用原版大小或更大。
- 起始星球类型只影响新开存档；不同星球的原始生态、起始基地、地图默认大小不同。
- 植物/动物的「数量」是密度倍率，不是精确株数/只数；实际生成数量还受地图空间、生态和总密度影响。
- **镍火山**：游戏本体没有对应的世界生成 prefab/template，无法像其他金属火山一样作为候选生成；本 Mod 未伪造该内容。DLC5 中部分没有独立资源产出/图标的装饰性植物与生物也未加入，避免生成无效物种。切换为类地/森林/沼泽/谷神星/史前星时，仍会移除跨星球传送门 POI，并保留单星球 + 太空资源点结构。
- 原版 Aquatic 星群会生成“跨星球传送门”POI 和故事特质，本 Mod 为避免单星球下的无效内容将其关闭/移除；切换到其他起始星球时同样会清理这类跨星球规则。
- **缩略图素材**：
  - [wzx-0/noOxygenCalculator](https://github.com/wzx-0/noOxygenCalculator) 提供了 `public/icons/`（按 prefab 命名的 96×96 WebP，共 627 张）和 `shared/catalog.json`；已按 `iconKey` 精确替换绝大多数泉/火山、植物、动物图标。
  - 生态场景图及个别缺失图来自 [mengzhishang123/oni-release](https://github.com/mengzhishang123/oni-release) 发布包内置素材（安装包解包提取）。
  - 仍有两项（软泥怪、海仙女）没有找到对应素材，保留 Mod 自带图标；DLC2 地热设施图标为自制标记图。
- 旧版候选选择界面已实测可正常打开/点击/保存，单星球世界生成成功（测试存档「单星球测试1」为 1 颗小行星 + 3 名复制人）；起始星球切换补丁已验证能把世界解析为 `expansion1::worlds/TerraMoonlet`（160×274）。本次新增的逐项 −/＋ 数量控件因测试机锁屏未完成最终视觉验证；其他星球的完整世界生成仍建议实测。如新开存档报错请把 `Player.log` 最后几行发给作者（或看日志中 `[SoloAquaticMod]` 字样）。
