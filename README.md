# ChatBy - 跨平台 AI 聊天应用

一个基于 .NET MAUI 开发的跨平台 AI 聊天应用，支持 Windows、Android、iOS 和 macOS。

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![MAUI](https://img.shields.io/badge/MAUI-Latest-512BD4?logo=dotnet)
![License](https://img.shields.io/github/license/yourusername/ChatBy)

## ✨ 特性

- 🎨 **现代化 UI**: 精心设计的用户界面，流畅的动画效果
- 💬 **智能对话**: 支持与 AI 模型进行自然对话
- 🔐 **安全存储**: API 密钥安全地保存在本地设备
- 🌐 **跨平台**: 一套代码，运行在多个平台
- ⚡ **高性能**: 使用 CollectionView 优化消息列表性能
- 🎯 **简洁配置**: 简单直观的设置界面

## 📸 截图

### 聊天界面
- 现代化的消息气泡设计
- 清晰的用户/AI 消息区分
- 实时显示消息时间
- 流畅的加载动画

### 设置界面
- 卡片式布局
- 友好的表单设计
- 实时状态反馈
- 连接测试功能

## 🚀 快速开始

### 前置要求

- .NET 8 SDK
- Visual Studio 2022 或 Visual Studio Code
- MAUI 工作负载

### 安装 MAUI 工作负载

```bash
dotnet workload install maui
```

### 克隆项目

```bash
git clone https://github.com/yourusername/ChatBy.git
cd ChatBy
```

### 运行项目

```bash
# 还原依赖
dotnet restore

# 运行 Windows 版本
dotnet build -f net8.0-windows10.0.19041.0 -t:Run

# 运行 Android 版本（需要连接设备或模拟器）
dotnet build -f net8.0-android -t:Run
```

## 🔧 配置

1. 启动应用后，导航到 **设置** 页面
2. 填写以下信息：
   - **API URL**: 你的 AI 服务 API 地址（例如：`https://api.openai.com`）
   - **API Key**: 你的 API 密钥
   - **模型名称**: 使用的模型（例如：`gpt-4`、`claude-3-opus`）
3. 点击 **测试连接** 验证配置
4. 点击 **保存设置** 保存配置

## 🏗️ 架构

项目使用 MVVM (Model-View-ViewModel) 架构模式：

```
ChatBy/
├── Models/ChatMessage.cs         # 聊天消息模型
├── ViewModels/ChatPageViewModel.cs # 聊天页面视图模型
├── ChatPage.xaml                 # 聊天页面 UI
├── ChatPage.xaml.cs              # 聊天页面逻辑
├── SettingsPage.xaml             # 设置页面 UI
├── SettingsPage.xaml.cs          # 设置页面逻辑
├── API.cs                        # API 服务类
└── AppShell.xaml                 # Shell 导航结构
```

## 🎨 UI 设计

### 设计系统

- **主色调**: Indigo (#4F46E5)
- **背景色**: Light Gray (#F5F7FB)
- **文字色**: Dark Gray (#1F2937)
- **圆角半径**: 20-28px
- **阴影**: 柔和的投影效果

### 组件

- 使用 Border 替代 Frame 以获得更好的性能
- CollectionView 用于高效的列表渲染
- 自定义消息气泡设计
- 响应式布局适配各种屏幕

## 📦 发布

查看 [RELEASE.md](RELEASE.md) 了解详细的发布流程。

### 快速发布

```bash
# 创建标签并推送
git tag v1.0.0
git push origin v1.0.0
```

这将自动触发 GitHub Actions 构建并创建 Release。

## 🛠️ 技术栈

- **.NET 8**: 最新的 .NET 框架
- **MAUI**: 跨平台 UI 框架
- **XAML**: 声明式 UI 标记语言
- **C#**: 主要编程语言
- **GitHub Actions**: CI/CD 自动化

## 🤝 贡献

欢迎贡献！请随时提交 Pull Request。

1. Fork 本项目
2. 创建特性分支 (`git checkout -b feature/AmazingFeature`)
3. 提交更改 (`git commit -m 'Add some AmazingFeature'`)
4. 推送到分支 (`git push origin feature/AmazingFeature`)
5. 开启 Pull Request

## 📄 许可证

本项目采用 MIT 许可证 - 查看 [LICENSE](LICENSE) 文件了解详情

## 🙏 致谢

- Microsoft MAUI 团队
- .NET 社区
- 所有贡献者

## 📞 联系方式

如有问题或建议，请：
- 提交 Issue
- 发送 Pull Request
- 联系维护者

---

使用 ❤️ 和 .NET MAUI 构建
