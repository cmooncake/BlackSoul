SoulsLearning 单机类魂学习项目

Unity 工程目录：SoulsLearning
已从工程配置核验的编辑器：Unity 2022.3.62f3c1
URP：14.0.12
其他实际依赖：SoulsLearning/Packages/manifest.json 和 packages-lock.json

打开方式
在 Unity Hub 中添加本仓库内的 SoulsLearning 文件夹，使用对应编辑器打开。
首次打开需要恢复包依赖和导入资源；Library 不在版本控制中。
当前完成教学单元00–04，单元05进行中：已实现实验角色移动、重力、相机、输入和暂停；尚不是完整游戏。
当前验证场景：Assets/Scenes/MotorLab.unity。基础实验保留在 LearningLab.unity。
Input System：1.19.0；Cinemachine：3.1.8；使用新输入后端。

另一台设备上的手柄验证（待完成）
1. 拉取 main 最新提交，用上述编辑器打开 SoulsLearning，等待包恢复与编译完成，确认 Console 无错误。
2. 打开 Assets/Scenes/MotorLab.unity，连接手柄；Window > Analysis > Input Debugger 中确认设备被识别为 Gamepad 或其派生类型。
3. 进入 Play 并聚焦 Game 视图：左摇杆轻推/推满应有速度差；右摇杆持续偏转应持续转镜头、回中后停止。
4. 右肩键触发一次攻击请求日志；Start 打开/关闭暂停面板。暂停时移动、视角和攻击应停用，恢复后正常。
5. 回归 WASD、鼠标视角、鼠标左键和 Esc；记录设备型号、连接方式、Console 错误与各项结果。
6. 退出 Play。若改动场景或配置需要保存，再提交和推送；真实手柄验收尚未在本机执行。
当前 Build Settings 仍以 LearningLab 为启用场景。若需要构建 MotorLab 测试程序，请先将 MotorLab 加入构建列表并设为第一个启用场景。

教学资料
教学技术文档.txt：架构、模块职责、教学顺序和验收标准。
教学进度.json：掌握证据、误区与下一次起点。
research/：原系列来源索引、梳理与阅读笔记。
原始第三方字幕和摘录仅保留本地，索引中的字幕相对路径在新克隆中可能不存在。

版本控制约定
提交 Assets（含 .meta）、Packages、ProjectSettings 与教学资料。
不提交 Library、Temp、Logs、UserSettings、构建产物、凭据和机器本地配置。
素材增大后评估 Git LFS；当前未配置 LFS 跟踪规则，不要求恢复工程时安装 LFS。
远程仓库：https://github.com/cmooncake/BlackSoul.git
主分支：main。使用 git status 检查本地改动与远程跟踪状态。
