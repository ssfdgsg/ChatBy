# ChatBy 发布指南

## 自动发布流程

本项目配置了 GitHub Actions 自动构建和发布流程。

### 方式 1: 自动发布（推荐）

当你推送一个以 `v` 开头的标签时，会自动触发构建和发布：

```bash
# 创建并推送标签
git tag v1.0.0
git push origin v1.0.0
```

这将自动：
1. 构建 Windows x64 和 ARM64 版本
2. 构建 Android APK
3. 创建 GitHub Release
4. 上传所有编译文件到 Release

### 方式 2: 手动触发发布

你可以在 GitHub 仓库的 Actions 页面手动触发发布：

1. 进入仓库的 **Actions** 标签页
2. 选择 **Build and Publish Release** 工作流
3. 点击 **Run workflow**
4. 填写以下信息：
   - **Release tag**: 版本标签（例如：v1.0.0）
   - **Release name**: 发布名称（例如：ChatBy v1.0.0）
   - **Release notes**: 更新说明（可选）
5. 点击 **Run workflow** 按钮

## 本地构建

### Windows 平台

```bash
# 还原依赖
dotnet restore ChatBy.csproj

# 构建 Windows x64 版本
dotnet publish ChatBy.csproj -c Release -f net8.0-windows10.0.19041.0 -p:RuntimeIdentifier=win10-x64 -o ./publish/windows-x64

# 构建 Windows ARM64 版本
dotnet publish ChatBy.csproj -c Release -f net8.0-windows10.0.19041.0 -p:RuntimeIdentifier=win10-arm64 -o ./publish/windows-arm64
```

### Android 平台

```bash
# 构建 Android APK
dotnet publish ChatBy.csproj -c Release -f net8.0-android -o ./publish/android
```

### macOS/iOS 平台

```bash
# 构建 macOS 版本（需要在 macOS 系统上运行）
dotnet publish ChatBy.csproj -c Release -f net8.0-maccatalyst -o ./publish/macos

# 构建 iOS 版本（需要在 macOS 系统上运行）
dotnet publish ChatBy.csproj -c Release -f net8.0-ios -o ./publish/ios
```

## 发布版本说明

每个 Release 包含：

- **ChatBy-Windows-x64.zip**: Windows 10/11 (64位) 版本
- **ChatBy-Windows-arm64.zip**: Windows 11 ARM64 版本
- **ChatBy-Android.apk**: Android 5.0+ 版本

## 版本号规范

使用语义化版本号：`v主版本号.次版本号.修订号`

例如：
- `v1.0.0` - 首次正式发布
- `v1.1.0` - 新增功能
- `v1.0.1` - 错误修复

## 注意事项

1. 确保在发布前已经充分测试
2. 更新 Release notes 说明新功能和修复的问题
3. iOS 和 macOS 构建需要 Apple 开发者账号和证书
4. Android 发布到 Play Store 需要签名密钥

## UI 优化说明

最新版本包含以下 UI 优化：

### 聊天页面 (ChatPage)
- ✨ 全新的现代化设计风格
- 💬 改进的消息气泡，使用 CollectionView 提升性能
- 🎨 使用专业配色方案（Indigo 主色调）
- 🔄 优化的加载指示器和状态显示
- 📱 响应式布局，适配各种屏幕尺寸
- ⚡ 更流畅的消息滚动动画

### 设置页面 (SettingsPage)
- 🎯 卡片式设计，视觉层次更清晰
- 🔐 改进的输入框样式和密码保护
- 🎨 彩色状态提示（成功/错误/警告/信息）
- 💡 内置使用提示和帮助信息
- 🖼️ 使用图标增强视觉效果

### 技术改进
- 使用 MVVM 架构模式
- 添加 ChatMessage 模型类
- 添加 ChatPageViewModel 视图模型
- 改进的数据绑定和状态管理
- 更好的错误处理和用户反馈
