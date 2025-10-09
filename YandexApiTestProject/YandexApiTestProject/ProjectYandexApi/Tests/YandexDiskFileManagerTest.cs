using System.Net;
using System.Text;
using Aquality.Selenium.Browsers;
using Aquality.Selenium.Core.Logging;
using RestSharp;
using YandexApiTestProject.Core;
using YandexApiTestProject.Core.Tests;
using YandexApiTestProject.Core.Utils;
using YandexApiTestProject.ProjectYandexApi.Models;
using YandexApiTestProject.ProjectYandexApi.Models.TestData;
using YandexApiTestProject.ProjectYandexApi.Pages;
using YandexApiTestProject.ProjectYandexApi.Repositories;

namespace YandexApiTestProject.ProjectYandexApi.Tests;

public class YandexDiskFileManagerTest : BaseTest
{
    [Test]
    public void FileManagerWorksCorrectly()
    {
        var homeForm = new HomeForm();
        var loginPage = new LoginForm();
        var diskForm = new DiskForm();
        var textFileViewForm = new TextFileViewForm();
        var imageViewModal = new ImageViewModal();
        var deleteModalForm = new DeleteModalForm();

        var yandexDiskClient = new YandexDiskApiClient();

        var testData = TestDataManager<TestData>.GetTestData(ConfigManager.Instance.GetConfig().TestDataPath.FileName);
        var resourceData = testData.ResourcesData;

        Logger.Instance.Info("Step 1: Open Home Page");
        Assert.That(homeForm.State.WaitForDisplayed(), Is.True, $"{homeForm.Name} did not load");

        Logger.Instance.Info("Step 2: Authorization");
        homeForm.ClickLogin();
        Assert.That(loginPage.State.WaitForDisplayed(), Is.True, $"{loginPage.Name} did not load");

        loginPage.EnterLogin(testData.UserData.Login);
        loginPage.ClickLogin();
        Assert.That(diskForm.State.WaitForDisplayed(), Is.True, $"{diskForm.Name} did not load");

        Logger.Instance.Info("Step 3: Creating random txt file with api request");
        var filePath = string.Format(resourceData.TestTxtUploadPath, resourceData.TestTxtFileName);
        var uploadUrlResponse = yandexDiskClient.GetUploadUrl(filePath);
        Assert.That(uploadUrlResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Upload url did not response");

        var txtFileContent = RandomUtility.GenerateText(resourceData.TextLength);
        var txtFileContentBytes = Encoding.UTF8.GetBytes(txtFileContent);
        var uploadTxtResponse = yandexDiskClient.UploadFile(uploadUrlResponse.Data.Href, txtFileContentBytes, ContentType.Plain);
        Assert.That(uploadTxtResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Upload text file did not response");

        Logger.Instance.Info("Step 4: Check txt file created in yandex disk with correct name");
        Assert.That(diskForm.GetFileElementDisplayName(resourceData.TestTxtFileName), Is.EqualTo(resourceData.TestTxtFileName), "File name doesn't match");

        Logger.Instance.Info("Step 5: Open txt file in new tab and check content is correct");
        diskForm.OpenFile(resourceData.TestTxtFileName);
        AqualityServices.Browser.Tabs().SwitchToLast();
        Assert.Multiple(() =>
        {
            Assert.That(textFileViewForm.State.WaitForDisplayed(), Is.True, $"{textFileViewForm.Name} did not load");
            Assert.That(textFileViewForm.GetFileContent(), Is.EqualTo(txtFileContent), "Created text file content doesn't match");
        });

        AqualityServices.Browser.Tabs().Close();
        AqualityServices.Browser.Tabs().SwitchToLast();
        Assert.That(diskForm.State.WaitForDisplayed(), Is.True, $"{diskForm.Name} did not load");

        Logger.Instance.Info($"Step 6: Change .txt extension to {resourceData.NewFileExtension}");
        var changeExtensionResponse = yandexDiskClient.ChangeFileExtension(filePath, resourceData.NewFileExtension);
        Assert.That(changeExtensionResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Change extension failed");

        Logger.Instance.Info("Step 7: Check file extension changed in UI");
        var newFileName = Path.ChangeExtension(resourceData.TestTxtFileName, resourceData.NewFileExtension);
        Assert.Multiple(() =>
        {
            Assert.That(diskForm.WaitForFileElementDisplay(newFileName), Is.True, "file not found after extension change");
            Assert.That(diskForm.WaitForFileElementDisappear(resourceData.TestTxtFileName), Is.True, "old file still exists after extension change");
            Assert.That(diskForm.GetFileExtension(newFileName), Is.EqualTo(resourceData.NewFileExtension), "File extension doesn't match");
        });

        Logger.Instance.Info("Step 8: Upload image with same name (overwrite)");
        var newFilePath = Path.ChangeExtension(filePath, resourceData.NewFileExtension);
        var uploadImageResponse = yandexDiskClient.GetUploadUrl(newFilePath, overwrite: true);
        var jpgFileContent = File.ReadAllBytes(ProjectPathsUtility.GetDataFilePath(resourceData.TestImagePath));
        var uploadImageResult = yandexDiskClient.UploadFile(uploadImageResponse.Data.Href, jpgFileContent, resourceData.ImageContentType);
        Assert.That(uploadImageResult.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Image upload failed");

        AqualityServices.Browser.Refresh();
        Assert.That(diskForm.State.WaitForDisplayed(), Is.True, $"{diskForm.Name} did not load after refresh");

        Logger.Instance.Info("Step 9: Open and verify image");
        diskForm.OpenFile(newFileName);
        Assert.That(imageViewModal.State.WaitForDisplayed(), Is.True, $"{imageViewModal.Name} not opened");

        var downloadLinkResponse = yandexDiskClient.GetDownloadUrl(newFilePath);
        Assert.That(downloadLinkResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Download url did not response");
        
        var downloadResponse = yandexDiskClient.DownloadFile(downloadLinkResponse.Data.Href);
        var downloadedBytes = downloadResponse.RawBytes;
        var originalBytes = File.ReadAllBytes(ProjectPathsUtility.GetDataFilePath(resourceData.TestImagePath));

        Assert.That(downloadedBytes.SequenceEqual(originalBytes), Is.True, "Downloaded image content doesn't match original");

        imageViewModal.Close();
        Assert.That(imageViewModal.State.WaitForNotDisplayed(), Is.True, $"{imageViewModal.Name} not closed");

        Logger.Instance.Info("Step 10: Drag file to trash");
        diskForm.DragFileToTrash(newFileName);
        Assert.That(deleteModalForm.State.WaitForDisplayed(), Is.True, $"{deleteModalForm.Name} did not load");

        deleteModalForm.SubmitDelete();

        Logger.Instance.Info("Step 11: Check file is in trash via API");
        FileItem? fileInTrash = null;
        AqualityServices.ConditionalWait.WaitForTrue(() =>
        {
            var trashResponse = yandexDiskClient.GetTrashItemsInfo();
            if (trashResponse.IsSuccessful && trashResponse.Data.FilesListResponse?.Items != null)
            {
                fileInTrash = trashResponse.Data.FilesListResponse.Items.FirstOrDefault(item => item.Name == newFileName);
                return fileInTrash != null;
            }
            return false;
        }, timeout: TimeSpan.FromSeconds(ConfigManager.Instance.GetConfig().SessionSettings.WaitTrashInfoResponseSecondsTime));

        Assert.That(fileInTrash, Is.Not.Null, $"File {newFileName} not found in trash");
        Assert.That(fileInTrash.OriginPath, Is.EqualTo($"{resourceData.DiskCore}{newFileName}"), "Origin path doesn't match");
        
        Logger.Instance.Info("Step 12: Restore file from trash via API");
        var trashFilePath = fileInTrash.Path.Replace(resourceData.TrashCore, string.Empty);
        var restoreResponse = yandexDiskClient.RestoreFile(trashFilePath, newFileName, true);
        Assert.That(restoreResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Restore from trash failed");

        Logger.Instance.Info("Step 13: Check file is restored in UI");
        Assert.That(diskForm.WaitForFileElementDisplay(newFileName), Is.True, "File not restored to disk");

        Logger.Instance.Info("Step 14: Delete file permanently via API");
        var deletePermanentResponse = yandexDiskClient.DeleteFile(newFilePath, true);
        Assert.That(deletePermanentResponse.StatusCode, Is.EqualTo(HttpStatusCode.NoContent), "Permanent delete failed");

        Logger.Instance.Info("Step 15: Сheck file is gone from UI");
        AqualityServices.Browser.Refresh();
        Assert.That(diskForm.WaitForFileElementDisappear(newFileName), Is.True, "File still visible after permanent delete");
    }
}