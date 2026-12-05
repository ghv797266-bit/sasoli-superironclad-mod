# sasoli-superironclad-mod

一个用于《杀戮尖塔 2》（Slay the Spire 2）的非官方模组，围绕铁甲战士扩展玩法，包含流派、卡牌、能力和遗物等内容。

本仓库用于保存模组源码和开发历史。不同发布版本可在 [Releases](https://github.com/ghv797266-bit/sasoli-superironclad-mod/releases) 页面查看。

## 项目内容

- 铁甲战士流派相关逻辑，包括鲜血和军团相关内容。
- 自定义卡牌、能力和遗物。
- 中文和英文本地化资源。

具体内容以所下载版本的代码和发布说明为准。

## 开发环境

当前项目配置使用：

- Godot 4.5.1 .NET 版（支持 C# 的版本）。
- .NET 9 SDK。
- x64 编译目标。
- 本地安装的《杀戮尖塔 2》。

游戏更新可能影响模组接口，请使用与目标游戏版本匹配的依赖进行编译和测试。

## 获取本地依赖

**本仓库不包含 `0Harmony.dll` 和 `sts2.dll`。这两个文件均从你自己安装的游戏本地文件中获取。**

1. 在 Steam 游戏库中右键《杀戮尖塔 2》，选择“管理 → 浏览本地文件”。
2. 在打开的游戏安装目录及其子目录中查找 `0Harmony.dll` 和 `sts2.dll`。
3. 将这两个文件复制到本项目根目录下的 `lib` 文件夹；如果没有该文件夹，请自行创建。

目录结构如下：

```text
sasoli-superironclad-mod/
├── lib/
│   ├── 0Harmony.dll
│   └── sts2.dll
├── project.godot
├── sasoli_superironclad_mod.csproj
└── README.md
```

请复制文件，不要移动或删除游戏原目录中的文件。不同游戏版本的目录结构可能不同，因此这里不指定固定的 DLL 所在子目录。

这两个 DLL 已加入 `.gitignore`，仅用于本地开发，不随本仓库源码分发。

## 打开与编译

1. 下载或克隆本仓库。
2. 按上述步骤准备本地依赖。
3. 使用 Godot .NET 版导入根目录下的 `project.godot`，或使用支持 C# 的开发工具打开 `.sln` 文件。
4. 检查 `.csproj` 中的依赖引用路径，确保指向本机实际的 DLL 文件。
5. 在项目根目录执行：

```sh
dotnet build sasoli_superironclad_mod.csproj
```

当前项目还保留了指向 `../mods/lib/` 的依赖引用。如果你的目录结构不同，请在本地将引用统一到准备好的 `lib/` 目录，避免重复引用或找不到依赖。

编译配置会将模组 DLL 和调试符号复制到 `build/` 目录。编译输出不等于完整安装包；实际运行还需要相应资源及模组加载配置。

## 下载与安装

如需直接游玩，请优先查看 [Releases](https://github.com/ghv797266-bit/sasoli-superironclad-mod/releases) 中对应版本的发布说明和安装附件。

GitHub 自动生成的 `Source code` 压缩包是源码，不代表可以直接安装的模组包。安装方式和兼容的游戏版本以各次发布说明为准。

## 主要目录

| 路径 | 内容 |
| --- | --- |
| `style/` | 当前工作版本的流派、卡牌、能力和遗物相关代码 |
| `images/` | 图片资源 |
| `sasoli_superironclad_mod/localization/` | 中文和英文本地化文本 |
| `lib/` | 本地准备的开发依赖，不包含在仓库中 |
| `build/` | 本地编译输出，不包含在仓库中 |
| `mymodinitializer.cs` | 模组初始化与内容注册 |
| `bloodstylecontroller.cs` | 流派相关控制逻辑 |

## 反馈问题

可以通过本仓库的 Issues 反馈问题。请尽量提供游戏版本、模组版本、复现步骤和相关报错日志。

## 声明

本项目是非官方玩家模组，与游戏官方无隶属关系。《杀戮尖塔 2》及相关游戏内容的权利归各自权利人所有；Harmony 等第三方依赖遵循各自许可证。
