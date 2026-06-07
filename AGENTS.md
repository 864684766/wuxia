# AI 开发指引（WyjhlPixel）

## 每次会话必读

1. **[docs/NPC_SPRITE_WHITE_HAIR_AND_TRANSPARENCY.md](docs/NPC_SPRITE_WHITE_HAIR_AND_TRANSPARENCY.md)** — NPC 白边、白发、头部透底：根因、禁止项、道士 S100 标杆实现、新角色检查清单。  
   **修改 `SceneCharacters/`、NPC 贴图加载/绘制、纹理后处理前必须先读。**

2. **[docs/SCENE_CHARACTERS.md](docs/SCENE_CHARACTERS.md)** — 场景 NPC 目录约定与动画接入。

Cursor 规则 `.cursor/rules/npc-white-hair-rendering.mdc` 与上文文档同步（`alwaysApply: true`）。

## 其他文档

| 文档 | 用途 |
|------|------|
| [README.md](README.md) | 项目结构、编译运行、新手村概览 |
| [docs/WALKABILITY_COLLISION_MAP.md](docs/WALKABILITY_COLLISION_MAP.md) | 行走碰撞 |
| [docs/DEBUG_REPORTING.md](docs/DEBUG_REPORTING.md) | 调试 overlay |
