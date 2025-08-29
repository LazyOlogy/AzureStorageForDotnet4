using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Reflection;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using Microsoft.WindowsAzure;
using System.IO; // Added for FileInfo

namespace AzureStorageForDotnet4
{
    /// <summary>
    /// TLS 版本設定輔助類別
    /// </summary>
    public static class TlsHelper
    {


    }

    /// <summary>
    /// Azure Storage 連接字串測試工具
    /// </summary>
    public class ConnectionStringTester
    {
        /// <summary>
        /// 列出所有 Blob 容器
        /// </summary>
        /// <param name="blobClient">Blob 用戶端</param>
        public static void ListContainers(CloudBlobClient blobClient)
        {
            try
            {
                Console.WriteLine("\n正在列出 Azure Blob Storage 容器...");
                Console.WriteLine("=====================================");

                // 嘗試列出容器 (這會觸發實際的網路請求)
                var containers = blobClient.ListContainers();

                if (!containers.Any())
                {
                    Console.WriteLine("沒有找到任何容器");
                }
                else
                {
                    int containerCount = 0;
                    foreach (var container in containers)
                    {
                        containerCount++;
                        Console.WriteLine("容器 {0}: {1}", containerCount, container.Name);
                        Console.WriteLine("  URI: {0}", container.Uri);
                        Console.WriteLine("  建立時間: {0}", container.Properties.LastModified);
                        Console.WriteLine("-------------------------------------");
                    }
                    Console.WriteLine("總共找到 {0} 個容器", containerCount);
                }
                Console.WriteLine("=== 容器列表完成 ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine("列出容器時發生錯誤: " + ex.Message);
            }
        }

        /// <summary>
        /// 建立 test 容器
        /// </summary>
        /// <param name="blobClient">Blob 用戶端</param>
        public static void CreateContainer(CloudBlobClient blobClient,string containerName)
        {
            try
            {
                Console.WriteLine("\n正在建立 {0} 容器...", containerName);
                Console.WriteLine("=====================================");

                // 取得容器的參考
                CloudBlobContainer testContainer = blobClient.GetContainerReference(containerName);

                // 檢查容器是否已存在
                if (testContainer.Exists())
                {
                    Console.WriteLine("✓ {0} 容器已存在", containerName);
                    Console.WriteLine("  容器名稱: {0}", testContainer.Name);
                    Console.WriteLine("  URI: {0}", testContainer.Uri);
                    Console.WriteLine("  建立時間: {0}", testContainer.Properties.LastModified);
                }
                else
                {
                    // 建立新容器
                    testContainer.Create();
                    Console.WriteLine("✓ 成功建立 {0} 容器", containerName);
                    Console.WriteLine("  容器名稱: {0}", testContainer.Name);
                    Console.WriteLine("  URI: {0}", testContainer.Uri);
                    Console.WriteLine("  建立時間: {0}", testContainer.Properties.LastModified);
                }

                Console.WriteLine("=== {0} 容器建立完成 ===", containerName);
            }
            catch (StorageException ex)
            {
                Console.WriteLine("✗ 建立 {0} 容器時發生 Azure Storage 錯誤: " + ex.Message, containerName);
                if (ex.RequestInformation != null)
                {
                    Console.WriteLine("HTTP 狀態碼: " + ex.RequestInformation.HttpStatusCode);
                    Console.WriteLine("錯誤訊息: " + ex.RequestInformation.HttpStatusMessage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("✗ 建立 {0} 容器時發生錯誤: " + ex.Message, containerName);
                Console.WriteLine("錯誤類型: " + ex.GetType().Name);
            }
        }

        /// <summary>
        /// 刪除容器
        /// </summary>
        /// <param name="blobClient">Blob 用戶端</param>
        /// <param name="containerName">要刪除的容器名稱</param>
        public static void DeleteContainer(CloudBlobClient blobClient, string containerName)
        {
            try
            {
                Console.WriteLine("\n正在刪除 {0} 容器...", containerName);
                Console.WriteLine("=====================================");

                // 取得容器的參考
                CloudBlobContainer container = blobClient.GetContainerReference(containerName);

                // 檢查容器是否存在
                if (!container.Exists())
                {
                    Console.WriteLine("✗ {0} 容器不存在，無法刪除", containerName);
                    return;
                }

                // 顯示容器資訊
                Console.WriteLine("即將刪除的容器資訊:");
                Console.WriteLine("  容器名稱: {0}", container.Name);
                Console.WriteLine("  URI: {0}", container.Uri);
                Console.WriteLine("  建立時間: {0}", container.Properties.LastModified);

                // 確認刪除
                Console.WriteLine("\n警告: 刪除容器將同時刪除容器內的所有 Blob 檔案！");
                Console.WriteLine("請確認要刪除 {0} 容器嗎？(輸入 'yes' 確認): ", containerName);
                string confirm = Console.ReadLine();

                if (confirm.ToLower() == "yes")
                {
                    // 刪除容器
                    container.Delete();
                    Console.WriteLine("✓ 成功刪除 {0} 容器", containerName);
                }
                else
                {
                    Console.WriteLine("取消刪除 {0} 容器", containerName);
                }

                Console.WriteLine("=== 容器刪除操作完成 ===");
            }
            catch (StorageException ex)
            {
                Console.WriteLine("✗ 刪除 {0} 容器時發生 Azure Storage 錯誤: " + ex.Message, containerName);
                if (ex.RequestInformation != null)
                {
                    Console.WriteLine("HTTP 狀態碼: " + ex.RequestInformation.HttpStatusCode);
                    Console.WriteLine("錯誤訊息: " + ex.RequestInformation.HttpStatusMessage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("✗ 刪除 {0} 容器時發生錯誤: " + ex.Message, containerName);
                Console.WriteLine("錯誤類型: " + ex.GetType().Name);
            }
        }

        /// <summary>
        /// 上傳檔案到容器
        /// </summary>
        /// <param name="blobClient">Blob 用戶端</param>
        /// <param name="containerName">目標容器名稱</param>
        /// <param name="filePath">要上傳的檔案路徑</param>
        public static void UploadFile(CloudBlobClient blobClient, string containerName, string filePath)
        {
            try
            {
                Console.WriteLine("\n正在上傳檔案到 {0} 容器...", containerName);
                Console.WriteLine("=====================================");

                // 檢查檔案是否存在
                if (!System.IO.File.Exists(filePath))
                {
                    Console.WriteLine("✗ 檔案不存在: {0}", filePath);
                    return;
                }

                // 取得容器的參考
                CloudBlobContainer container = blobClient.GetContainerReference(containerName);

                // 檢查容器是否存在
                if (!container.Exists())
                {
                    Console.WriteLine("✗ 容器 {0} 不存在，無法上傳檔案", containerName);
                    return;
                }

                // 取得檔案資訊
                FileInfo fileInfo = new FileInfo(filePath);
                string fileName = fileInfo.Name;
                long fileSize = fileInfo.Length;

                // 自動判斷 Content-Type
                string contentType = GetContentType(fileName);

                Console.WriteLine("檔案資訊:");
                Console.WriteLine("  檔案名稱: {0}", fileName);
                Console.WriteLine("  檔案大小: {0} bytes ({1:F2} KB)", fileSize, fileSize / 1024.0);
                Console.WriteLine("  目標容器: {0}", containerName);
                Console.WriteLine("  Content-Type: {0}", contentType);

                // 取得 Blob 的參考
                CloudBlockBlob blob = container.GetBlockBlobReference(fileName);

                // 檢查 Blob 是否已存在
                if (blob.Exists())
                {
                    Console.WriteLine("警告: 檔案 {0} 已存在於容器中", fileName);
                    Console.WriteLine("是否要覆蓋？(輸入 'yes' 確認): ");
                    string confirm = Console.ReadLine();
                    
                    if (confirm.ToLower() != "yes")
                    {
                        Console.WriteLine("取消上傳檔案");
                        return;
                    }
                }

                // 設定 Content-Type
                blob.Properties.ContentType = contentType;

                // 上傳檔案
                Console.WriteLine("正在上傳檔案...");
                using (var fileStream = System.IO.File.OpenRead(filePath))
                {
                    blob.UploadFromStream(fileStream);
                }

                Console.WriteLine("✓ 成功上傳檔案 {0} 到容器 {1}", fileName, containerName);
                Console.WriteLine("  Blob URI: {0}", blob.Uri);
                Console.WriteLine("  檔案大小: {0} bytes", blob.Properties.Length);
                Console.WriteLine("  Content-Type: {0}", blob.Properties.ContentType);
                Console.WriteLine("  上傳時間: {0}", DateTime.Now);

                Console.WriteLine("=== 檔案上傳完成 ===");
            }
            catch (StorageException ex)
            {
                Console.WriteLine("✗ 上傳檔案時發生 Azure Storage 錯誤: " + ex.Message);
                if (ex.RequestInformation != null)
                {
                    Console.WriteLine("HTTP 狀態碼: " + ex.RequestInformation.HttpStatusCode);
                    Console.WriteLine("錯誤訊息: " + ex.RequestInformation.HttpStatusMessage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("✗ 上傳檔案時發生錯誤: " + ex.Message);
                Console.WriteLine("錯誤類型: " + ex.GetType().Name);
            }
        }

        /// <summary>
        /// 根據檔案副檔名自動判斷 Content-Type
        /// </summary>
        /// <param name="fileName">檔案名稱</param>
        /// <returns>Content-Type 字串</returns>
        private static string GetContentType(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return "application/octet-stream";

            string extension = Path.GetExtension(fileName).ToLowerInvariant();
            
            switch (extension)
            {
                // 圖片檔案
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".gif":
                    return "image/gif";
                case ".bmp":
                    return "image/bmp";
                case ".webp":
                    return "image/webp";
                case ".svg":
                    return "image/svg+xml";
                case ".ico":
                    return "image/x-icon";
                case ".tiff":
                case ".tif":
                    return "image/tiff";

                // 文件檔案
                case ".pdf":
                    return "application/pdf";
                case ".doc":
                    return "application/msword";
                case ".docx":
                    return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xls":
                    return "application/vnd.ms-excel";
                case ".xlsx":
                    return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".ppt":
                    return "application/vnd.ms-powerpoint";
                case ".pptx":
                    return "application/vnd.openxmlformats-officedocument.presentationml.presentation";

                // 文字檔案
                case ".txt":
                    return "text/plain";
                case ".html":
                case ".htm":
                    return "text/html";
                case ".css":
                    return "text/css";
                case ".js":
                    return "application/javascript";
                case ".json":
                    return "application/json";
                case ".xml":
                    return "application/xml";
                case ".csv":
                    return "text/csv";

                // 壓縮檔案
                case ".zip":
                    return "application/zip";
                case ".rar":
                    return "application/vnd.rar";
                case ".7z":
                    return "application/x-7z-compressed";
                case ".tar":
                    return "application/x-tar";
                case ".gz":
                    return "application/gzip";

                // 音訊檔案
                case ".mp3":
                    return "audio/mpeg";
                case ".wav":
                    return "audio/wav";
                case ".ogg":
                    return "audio/ogg";
                case ".m4a":
                    return "audio/mp4";
                case ".flac":
                    return "audio/flac";

                // 影片檔案
                case ".mp4":
                    return "video/mp4";
                case ".avi":
                    return "video/x-msvideo";
                case ".mov":
                    return "video/quicktime";
                case ".wmv":
                    return "video/x-ms-wmv";
                case ".flv":
                    return "video/x-flv";
                case ".webm":
                    return "video/webm";

                // 程式碼檔案
                case ".c":
                    return "text/x-c";
                case ".cpp":
                    return "text/x-c++src";
                case ".cs":
                    return "text/x-csharp";
                case ".java":
                    return "text/x-java-source";
                case ".py":
                    return "text/x-python";
                case ".php":
                    return "text/x-php";
                case ".rb":
                    return "text/x-ruby";
                case ".go":
                    return "text/x-go";
                case ".rs":
                    return "text/x-rust";

                // 其他常見檔案類型
                case ".rtf":
                    return "application/rtf";
                case ".odt":
                    return "application/vnd.oasis.opendocument.text";
                case ".ods":
                    return "application/vnd.oasis.opendocument.spreadsheet";
                case ".odp":
                    return "application/vnd.oasis.opendocument.presentation";

                // 預設值
                default:
                    return "application/octet-stream";
            }
        }

        /// <summary>
        /// 列出容器內的所有檔案
        /// </summary>
        /// <param name="blobClient">Blob 用戶端</param>
        /// <param name="containerName">容器名稱</param>
        public static void ListFilesInContainer(CloudBlobClient blobClient, string containerName)
        {
            try
            {
                Console.WriteLine("\n正在列出 {0} 容器內的檔案...", containerName);
                Console.WriteLine("=====================================");

                // 取得容器的參考
                CloudBlobContainer container = blobClient.GetContainerReference(containerName);

                // 檢查容器是否存在
                if (!container.Exists())
                {
                    Console.WriteLine("✗ 容器 {0} 不存在", containerName);
                    return;
                }

                // 列出容器內的所有 Blob
                var blobs = container.ListBlobs();

                if (!blobs.Any())
                {
                    Console.WriteLine("容器 {0} 內沒有檔案", containerName);
                }
                else
                {
                    int fileCount = 0;
                    foreach (var blob in blobs)
                    {
                        fileCount++;
                        if (blob is CloudBlockBlob blockBlob)
                        {
                            Console.WriteLine("檔案 {0}: {1}", fileCount, blockBlob.Name);
                            Console.WriteLine("  URI: {0}", blockBlob.Uri);
                            Console.WriteLine("  大小: {0} bytes ({1:F2} KB)", 
                                blockBlob.Properties.Length, 
                                blockBlob.Properties.Length / 1024.0);
                            Console.WriteLine("  類型: {0}", blockBlob.Properties.BlobType);
                            Console.WriteLine("  最後修改: {0}", blockBlob.Properties.LastModified);
                            Console.WriteLine("-------------------------------------");
                        }
                        else if (blob is CloudBlobDirectory directory)
                        {
                            Console.WriteLine("目錄 {0}: {1}", fileCount, directory.Prefix);
                            Console.WriteLine("  URI: {0}", directory.Uri);
                            Console.WriteLine("-------------------------------------");
                        }
                        else
                        {
                            Console.WriteLine("項目 {0}: {1}", fileCount, blob.Uri);
                            Console.WriteLine("-------------------------------------");
                        }
                    }
                    Console.WriteLine("總共找到 {0} 個項目", fileCount);
                }

                Console.WriteLine("=== 檔案列表完成 ===");
            }
            catch (StorageException ex)
            {
                Console.WriteLine("✗ 列出檔案時發生 Azure Storage 錯誤: " + ex.Message);
                if (ex.RequestInformation != null)
                {
                    Console.WriteLine("HTTP 狀態碼: " + ex.RequestInformation.HttpStatusCode);
                    Console.WriteLine("錯誤訊息: " + ex.RequestInformation.HttpStatusMessage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("✗ 列出檔案時發生錯誤: " + ex.Message);
                Console.WriteLine("錯誤類型: " + ex.GetType().Name);
            }
        }

        /// <summary>
        /// 刪除容器內的檔案
        /// </summary>
        /// <param name="blobClient">Blob 用戶端</param>
        /// <param name="containerName">容器名稱</param>
        /// <param name="fileName">要刪除的檔案名稱</param>
        public static void DeleteFile(CloudBlobClient blobClient, string containerName, string fileName)
        {
            try
            {
                Console.WriteLine("\n正在刪除 {0} 容器內的檔案 {1}...", containerName, fileName);
                Console.WriteLine("=====================================");

                // 取得容器的參考
                CloudBlobContainer container = blobClient.GetContainerReference(containerName);

                // 檢查容器是否存在
                if (!container.Exists())
                {
                    Console.WriteLine("✗ 容器 {0} 不存在", containerName);
                    return;
                }

                // 取得 Blob 的參考
                CloudBlockBlob blob = container.GetBlockBlobReference(fileName);

                // 檢查檔案是否存在
                if (!blob.Exists())
                {
                    Console.WriteLine("✗ 檔案 {0} 不存在於容器 {1} 中", fileName, containerName);
                    return;
                }

                // 顯示檔案資訊
                Console.WriteLine("即將刪除的檔案資訊:");
                Console.WriteLine("  檔案名稱: {0}", blob.Name);
                Console.WriteLine("  URI: {0}", blob.Uri);
                Console.WriteLine("  大小: {0} bytes ({1:F2} KB)", 
                    blob.Properties.Length, 
                    blob.Properties.Length / 1024.0);
                Console.WriteLine("  類型: {0}", blob.Properties.BlobType);
                Console.WriteLine("  最後修改: {0}", blob.Properties.LastModified);

                // 確認刪除
                Console.WriteLine("\n警告: 刪除檔案後無法復原！");
                Console.WriteLine("請確認要刪除檔案 {0} 嗎？(輸入 'yes' 確認): ", fileName);
                string confirm = Console.ReadLine();

                if (confirm.ToLower() == "yes")
                {
                    // 刪除檔案
                    blob.Delete();
                    Console.WriteLine("✓ 成功刪除檔案 {0}", fileName);
                }
                else
                {
                    Console.WriteLine("取消刪除檔案 {0}", fileName);
                }

                Console.WriteLine("=== 檔案刪除操作完成 ===");
            }
            catch (StorageException ex)
            {
                Console.WriteLine("✗ 刪除檔案時發生 Azure Storage 錯誤: " + ex.Message);
                if (ex.RequestInformation != null)
                {
                    Console.WriteLine("HTTP 狀態碼: " + ex.RequestInformation.HttpStatusCode);
                    Console.WriteLine("錯誤訊息: " + ex.RequestInformation.HttpStatusMessage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("✗ 刪除檔案時發生錯誤: " + ex.Message);
                Console.WriteLine("錯誤類型: " + ex.GetType().Name);
            }
        }


        internal class Program
        {
            static void Main(string[] args)
            {
                // 設定 TLS 版本以支援 Azure Storage
                Console.WriteLine("=== Azure Storage TLS 設定 ===");

                ServicePointManager.SecurityProtocol = (SecurityProtocolType)(Enum.Parse(typeof(SecurityProtocolType), "Tls12"));
                Console.WriteLine("✓ 已設定 TLS 1.2 支援");


                Console.WriteLine();

                try
                {
                    // 從設定檔或環境變數取得連接字串
                    string connectionString = CloudConfigurationManager.GetSetting("StorageConnectionString");


                    CloudStorageAccount storageAccount = CloudStorageAccount.Parse(connectionString);
                    CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

                    Console.WriteLine("✓ 成功連接到 Azure Storage");
                    Console.WriteLine("帳戶名稱: {0}", storageAccount.Credentials.AccountName);
                    Console.WriteLine("Blob 端點: {0}", storageAccount.BlobEndpoint);

                    // 主選單迴圈
                    bool continueRunning = true;
                    while (continueRunning)
                    {
                        // 顯示選單
                        Console.WriteLine("\n請選擇要執行的操作:");
                        Console.WriteLine("1. 列出所有容器");
                        Console.WriteLine("2. 建立容器");
                        Console.WriteLine("3. 刪除容器");
                        Console.WriteLine("4. 上傳檔案");
                        Console.WriteLine("5. 列出容器內檔案");
                        Console.WriteLine("6. 刪除檔案");
                        Console.WriteLine("7. 退出程式");
                        Console.WriteLine("請輸入選項 (1-7): ");

                        string choice = Console.ReadLine();

                        switch (choice)
                        {
                            case "1":
                                ListContainers(blobClient);
                                break;
                            case "2":
                                Console.WriteLine("請輸入要建立的容器名稱: ");
                                string containerName = Console.ReadLine();
                                CreateContainer(blobClient, containerName);
                                break;                        
                            case "3":
                                Console.WriteLine("請輸入要刪除的容器名稱: ");
                                string deleteContainerName = Console.ReadLine();
                                DeleteContainer(blobClient, deleteContainerName);
                                break;
                            case "4":
                                Console.WriteLine("請輸入要上傳檔案的容器名稱: ");
                                string uploadContainerName = Console.ReadLine();
                                Console.WriteLine("請輸入要上傳的檔案路徑: ");
                                string filePath = Console.ReadLine();
                                UploadFile(blobClient, uploadContainerName, filePath);
                                break;
                            case "5":
                                Console.WriteLine("請輸入要列出檔案的容器名稱: ");
                                string listFilesContainerName = Console.ReadLine();
                                ListFilesInContainer(blobClient, listFilesContainerName);
                                break;
                            case "6":
                                Console.WriteLine("請輸入要刪除檔案的容器名稱: ");
                                string deleteFileContainerName = Console.ReadLine();
                                Console.WriteLine("請輸入要刪除的檔案名稱: ");
                                string deleteFileName = Console.ReadLine();
                                DeleteFile(blobClient, deleteFileContainerName, deleteFileName);
                                break;
                            case "7":
                                Console.WriteLine("正在退出程式...");
                                continueRunning = false;
                                break;
                            default:
                                Console.WriteLine("無效的選項，請重新選擇");
                                break;
                        }

                        // 如果不是退出，等待一下讓使用者看到結果
                        if (continueRunning)
                        {
                            Console.WriteLine("\n按 Enter 鍵繼續...");
                            Console.ReadLine();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("發生錯誤: {0}", ex.Message);
                    Console.WriteLine("錯誤類型: {0}", ex.GetType().Name);
                }

                Console.WriteLine("\n按任意鍵結束...");
                Console.ReadKey();
            }
        }
    }
}

