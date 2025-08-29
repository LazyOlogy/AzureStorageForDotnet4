# Azure Blob Storage 管理工具

這是一個功能完整的 .NET Framework 4.0 Azure Blob Storage 管理工具，提供容器和檔案的完整 CRUD 操作。

## 🚀 主要功能

### 容器管理
- ✅ **列出所有容器** - 顯示容器名稱、URI、建立時間
- ✅ **建立容器** - 建立新的 Blob 容器
- ✅ **刪除容器** - 刪除指定容器（包含安全確認）

### 檔案管理
- ✅ **上傳檔案** - 上傳檔案到指定容器，自動判斷 Content-Type
- ✅ **列出容器內檔案** - 顯示容器內所有檔案的詳細資訊
- ✅ **刪除檔案** - 刪除指定容器內的指定檔案（包含安全確認）

### 系統功能
- ✅ **TLS 版本自動設定** - 自動設定 TLS 1.2 支援
- ✅ **互動式選單** - 持續運行的選單系統
- ✅ **完整錯誤處理** - 詳細的錯誤訊息和解決方案

## 🛠️ 技術規格

- **框架**: .NET Framework 4.0
- **Azure Storage SDK**: WindowsAzure.Storage 4.3.0
- **TLS 支援**: 自動設定 TLS 1.2/1.1/1.0
- **檔案類型**: 支援 60+ 種常見檔案格式

## 📋 系統需求

- Windows 作業系統
- .NET Framework 4.0 或更新版本
- Azure Storage 帳戶和連接字串
- 網路連線到 Azure Storage

## ⚙️ 安裝與設定

### 1. 取得專案
```bash
git clone [repository-url]
cd AzureStorageForDotnet4
```

### 2. 安裝 NuGet 套件
專案已包含以下套件：
- WindowsAzure.Storage (4.3.0)
- Microsoft.WindowsAzure.ConfigurationManager (1.8.0.0)
- Newtonsoft.Json (5.0.8)

### 3. 設定連接字串
在 `App.config` 中設定您的 Azure Storage 連接字串：

```xml
<add key="StorageConnectionString" 
     value="DefaultEndpointsProtocol=https;AccountName=YOUR_ACCOUNT;AccountKey=YOUR_KEY;EndpointSuffix=core.windows.net" />
```

### 4. 取得連接字串
1. 登入 [Azure 入口網站](https://portal.azure.com)
2. 導覽到您的 Storage 帳戶
3. 點選「存取金鑰」
4. 複製連接字串

## 🎯 使用指南

### 啟動程式
1. 在 Visual Studio 中開啟專案
2. 按 F5 執行程式
3. 程式會自動設定 TLS 版本並連接到 Azure Storage

### 操作選單
程式提供 7 個主要操作選項：

#### 1. 列出所有容器
- 顯示所有可用的容器
- 包含容器名稱、URI、建立時間等資訊

#### 2. 建立容器
- 輸入容器名稱
- 自動檢查容器是否已存在
- 建立新容器並顯示詳細資訊

#### 3. 刪除容器
- 輸入要刪除的容器名稱
- 顯示容器詳細資訊
- 需要輸入 'yes' 確認刪除（安全保護）

#### 4. 上傳檔案
- 輸入目標容器名稱
- 輸入要上傳的檔案完整路徑
- 自動判斷 Content-Type
- 檢查重複檔案並提供覆蓋選項

#### 5. 列出容器內檔案
- 輸入容器名稱
- 顯示容器內所有檔案的詳細資訊
- 包含檔案大小、類型、最後修改時間等

#### 6. 刪除檔案
- 輸入容器名稱和檔案名稱
- 顯示檔案詳細資訊
- 需要輸入 'yes' 確認刪除（安全保護）

#### 7. 退出程式
- 優雅地結束程式

## 🔧 支援的檔案類型

### 圖片檔案
- JPG/JPEG, PNG, GIF, BMP, WebP, SVG, ICO, TIFF

### 文件檔案
- PDF, DOC/DOCX, XLS/XLSX, PPT/PPTX

### 文字檔案
- TXT, HTML, CSS, JavaScript, JSON, XML, CSV

### 壓縮檔案
- ZIP, RAR, 7Z, TAR, GZ

### 音訊檔案
- MP3, WAV, OGG, M4A, FLAC

### 影片檔案
- MP4, AVI, MOV, WMV, FLV, WebM

### 程式碼檔案
- C, C++, C#, Java, Python, PHP, Ruby, Go, Rust

## 🚨 常見錯誤與解決方案

### TLS 版本不相容錯誤
**錯誤訊息**: "The TLS version of the connection is not permitted on this storage account"

**解決方案**:
- 程式會自動嘗試設定 TLS 1.2
- 如果失敗，會降級到 TLS 1.1 或 TLS 1.0
- 建議升級到 .NET Framework 4.5+ 以獲得更好的 TLS 支援

### 錯誤 400: 不正確的要求
**可能原因**:
- 帳戶名稱或金鑰錯誤
- 帳戶不存在或已被刪除
- 連接字串格式問題

**解決方案**:
- 檢查 Azure 入口網站中的帳戶資訊
- 重新產生帳戶金鑰
- 確認連接字串格式正確

### 檔案上傳失敗
**可能原因**:
- 目標容器不存在
- 檔案路徑錯誤
- 權限不足

**解決方案**:
- 先建立目標容器
- 檢查檔案路徑是否正確
- 確認 Azure Storage 帳戶權限

## 🔒 安全注意事項

- **連接字串安全**: 包含敏感資訊，請勿提交到版本控制系統
- **刪除操作**: 刪除容器或檔案需要明確確認
- **檔案覆蓋**: 上傳重複檔案時會詢問是否覆蓋
- **權限管理**: 確保 Azure Storage 帳戶有適當的權限設定

## 📊 輸出範例

### 容器列表
```
正在列出 Azure Blob Storage 容器...
=====================================
容器 1: mycontainer
  URI: https://mystorage.blob.core.windows.net/mycontainer
  建立時間: 2024-01-15 10:30:00
-------------------------------------
總共找到 1 個容器
=== 容器列表完成 ===
```

### 檔案上傳
```
正在上傳檔案到 test 容器...
=====================================
檔案資訊:
  檔案名稱: example.jpg
  檔案大小: 1024000 bytes (1000.00 KB)
  目標容器: test
  Content-Type: image/jpeg
正在上傳檔案...
✓ 成功上傳檔案 example.jpg 到容器 test
  Blob URI: https://mystorage.blob.core.windows.net/test/example.jpg
  檔案大小: 1024000 bytes
  Content-Type: image/jpeg
  上傳時間: 2024-01-15 15:30:00
=== 檔案上傳完成 ===
```

## 🚀 進階功能

### 自動 Content-Type 判斷
- 根據檔案副檔名自動設定正確的 MIME 類型
- 支援 60+ 種檔案格式
- 提升網頁應用和 API 的相容性

### 持續運行選單
- 操作完成後自動回到主選單
- 支援連續執行多個操作
- 無需重新啟動程式

### 完整錯誤處理
- 詳細的錯誤訊息和診斷資訊
- 針對不同錯誤類型提供具體解決方案
- 使用者友善的錯誤提示

## 🤝 貢獻與支援

如果您發現問題或有改進建議，歡迎：
1. 提交 Issue 描述問題
2. 提交 Pull Request 提供改進
3. 分享使用經驗和最佳實踐

## 📄 授權

此專案採用 MIT 授權條款。

## 🔗 相關連結

- [Azure Blob Storage 文件](https://docs.microsoft.com/azure/storage/blobs/)
- [.NET Framework 下載](https://dotnet.microsoft.com/download/dotnet-framework)
- [Azure 入口網站](https://portal.azure.com)

---

**注意**: 此工具專為 .NET Framework 4.0 環境設計，如需更現代的解決方案，建議使用 .NET 5+ 和最新的 Azure Storage SDK。
