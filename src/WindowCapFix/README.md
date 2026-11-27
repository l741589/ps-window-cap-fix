# 窗口上限修复 / Window Cap Fix

修复《Probably Stolen》里“容器/机器小面板开多了，最早打开的那个会自动关闭”的问题。

## 原因

游戏内置的 `WindowsHandler` 每帧统计可移动窗口，
如果超过了25个，则会关闭 visibleWindows 里第一个（最早显示）的

## 本 MOD 做什么

只把上限改成配置值，游戏的计数、关闭、清理逻辑全部保留。

- 默认 **60** （原版为 **25**），可配置范围 **1–1000**
- 配置项在游戏的 **模组 → 设置**（Mods → 窗口上限修复 → 设置）里，是**输入框**，填入整数后回车或点“应用”立即生效
- 取值规则：`1–1000` 直接使用；`> 1000` 按 1000 处理；`0`、负数、无法解析时回到默认 **60**
- 输入框里填了非数字时，游戏会忽略这次修改并恢复当前值；手改配置文件写入非法内容则回落到 60
- 禁用 MOD 后会把当前场景的上限恢复成原版 25

## 注意

- 只影响“可移动窗口”的数量上限；不会改变 Esc 关闭、图钉、窗口位置记忆等其他行为。
- 上限过高时，同时渲染的面板变多，可能影响帧率，并把窗口堆满 letterbox 停靠区，请按机器情况调整。

## English

Fixes "older container/machine panels close automatically when too many are open".

## Why

The game's `WindowsHandler` counts movable windows every frame. If the count goes above 25, it closes the first one in `visibleWindows` (the oldest opened).

## What this MOD does

It only raises that cap; the game's counting, closing and cleanup logic stays untouched.

- Default **60** (native **25**), configurable **1–1000**
- The setting lives under **Mods → 窗口上限修复 / Window Cap Fix → Settings** and is an **input field**; type an integer, then press Enter or click Apply — it takes effect immediately
- Rules: `1–1000` is used as-is; `> 1000` becomes 1000; `0`, negative or unparseable values fall back to **60**
- Non-numeric input is ignored by the game and the field reverts to the current value; invalid content written into the config file falls back to 60
- Disabling the MOD restores the native limit 25 in the current scene

## Note

- Only the movable-window cap changes; Esc closing, pins and window-position memory are unaffected.
- A high cap means more panels rendered at once: it may cost frame rate and fill the letterbox dock. Adjust it to your machine.
