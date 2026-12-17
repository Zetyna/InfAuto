# InfAuto

In Falsus 的自动演奏 Mod，使用 MelonLoader 加载，支持 1.5.0 版本。

| 版本 | 游戏版本 | 加载器 | 平台 |
| --- | --- | --- | --- |
| 1.0.0 | 1.5.0 | MelonLoader 0.7.3 | Windows x64 |

## 功能

- 自动演奏，期间隐藏轨道光标。
- 结束后跳过结算，直接返回选曲页，不记录本次成绩。
- 在「游戏和 UI 设置」中添加独立的 Autoplay 开关。

## 安装

需要能正常启动游戏并生成 IL2CPP 程序集的 MelonLoader。游戏 1.5.0 使用元数据版本 108，安装原版 MelonLoader 0.7.3 后可能还需要更新 Cpp2IL 和 Il2CppInterop。

1. 将 `InfAuto.dll` 放入游戏根目录的 `Mods/` 文件夹。
2. 从 Steam 启动游戏。

## 使用

在「选项 → 游戏和 UI 设置 → 音符设定」中添加了 **Autoplay** 按钮。

开关状态保存在 `UserData/InfAuto.cfg`。配置文件不存在时，会自动创建并默认开启 Autoplay。

## 目录

```text
InfAuto/
├── Source/
│   ├── Auto/           谱面读取、自动演奏与结算跳转
│   ├── Interop/        IL2CPP 字段和方法绑定
│   ├── Settings/       设置界面与配置读写
│   └── Mod.cs          MelonLoader 入口
├── InfAuto.csproj
└── Test.ps1
```

## 构建

使用 .NET SDK 编译，目标框架为 `net6.0`。先通过 MelonLoader 启动一次游戏，确认已生成 `MelonLoader/Il2CppAssemblies/`。在工程目录打开 PowerShell 7，将下方路径改为本机游戏目录。

```powershell
$game = 'D:\SteamLibrary\steamapps\common\In Falsus'
dotnet build -c Release "-p:GameDir=$game"
./Test.ps1 -GameDir $game
```

构建产物为 `bin/Release/net6.0/InfAuto.dll`。测试脚本检查游戏方法和字段绑定、地面按键时序及天空轨道插值。

## 参考与致谢

本插件一定程度参考了 [HHim8826/InFalsusAutoPlay](https://github.com/HHim8826/InFalsusAutoPlay)。