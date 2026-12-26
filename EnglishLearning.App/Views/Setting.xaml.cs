using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core.Primitives;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Storage;
using EnglishLearning.BLL.Core;
using EnglishLearning.BLL.MAUI.Helper;
using EnglishLearning.BLL.MAUI.Manager;
using Microsoft.Maui.Controls.Shapes;
using SharpUtility.Extension;
using System;

namespace EnglishLearning.App.Views;

public partial class Setting : ContentPage
{
    private string projectUrl = "https://github.com/vi-wik/EnglishLearning";
    private PopupOptions popupOptions = new PopupOptions() { Shadow = null, Shape = new RoundRectangle() { CornerRadius = new CornerRadius(0, 0, 0, 0) } };

    public Setting()
    {
        InitializeComponent();

        this.Init();
    }

    private void Init()
    {
        this.lblVersion.Text = AppInfo.Current.VersionString;
        this.lblProjectUrl.Text = this.projectUrl;
    }

    private async void TapGestureRecognizer_FavoriteCategoryTapped(object sender, TappedEventArgs e)
    {
        FavoriteCategorySetting setting = (FavoriteCategorySetting)Activator.CreateInstance(typeof(FavoriteCategorySetting));

        await Navigation.PushAsync(setting);
    }

    private async void TapGestureRecognizer_CommonSettingTapped(object sender, TappedEventArgs e)
    {
        CommonSetting setting = (CommonSetting)Activator.CreateInstance(typeof(CommonSetting));

        await Navigation.PushAsync(setting);
    }    

    private async void TapGestureRecognizer_ClearMediaAccessHistoryTapped(object sender, TappedEventArgs e)
    {
        bool confirmed = await DisplayAlertAsync("询问?", "确定要清除媒体访问记录吗？", "是", "否");

        if (confirmed)
        {
            int affectedRows = await DataProcessor.ClearMediaAccessHistories();

            if (affectedRows > 0)
            {
                await DisplayAlertAsync("信息", $"媒体访问记录已被清除。", "确定");
            }
            else
            {
                await DisplayAlertAsync("信息", $"未清除任何记录。", "确定");
            }
        }
    }

    private async void TapGestureRecognizer_BackupDataTapped(object sender, TappedEventArgs e)
    {
        if (!(await PermissionHelper.CheckReadWritePermission(PermissionType.Write)))
        {
            return;
        }

        string targetFileName = $"english_{DateTime.Now.ToString("yyyyMMdd")}.db3";
 
        string dataFilePath = DataFileManager.DataFilePath;

        if (File.Exists(dataFilePath))
        {
            try
            {
                DataProcessor.ClearSqliteAllPools();

                using (FileStream fs = File.OpenRead(dataFilePath))
                {
                    var res = await FileSaver.SaveAsync(targetFileName, fs, new CancellationToken());

                    if (res.IsSuccessful)
                    {
                        await DisplayAlertAsync("提示", "备份完成", "确定");
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.LogException(ex);

                await DisplayAlertAsync("发生错误", ex.Message, "确定");
            }
        }
        else
        {
            await DisplayAlertAsync("提示", "数据文件不存在，无法备份！", "确定");
        }
    }

    private async void TapGestureRecognizer_ImportDataTapped(object sender, TappedEventArgs e)
    {
        if (!(await PermissionHelper.CheckReadWritePermission(PermissionType.Read)))
        {
            return;
        }

        var result = await FilePicker.Default.PickAsync();

        if (result != null && result.FullPath != null)
        {
            string filePath = result.FullPath;

            try
            {
                int affectedRows = await DataProcessor.ImportUserData(filePath, DataFileManager.DataFilePath);

                if (affectedRows > 0)
                {
                    await DisplayAlertAsync("信息", "导入成功。", "确定");
                }
                else
                {
                    await DisplayAlertAsync("信息", "未导入任何数据。", "确定");
                }
            }
            catch (Exception ex)
            {
                LogManager.LogException(ex);

                await DisplayAlertAsync("导入失败", ex.Message, "确定");
            }
        }
    }

    private async void TapGestureRecognizer_ViewLogTapped(object sender, TappedEventArgs e)
    {
        if (!(await PermissionHelper.CheckReadWritePermission(PermissionType.Read)))
        {
            return;
        }

        FileList fileList = (FileList)Activator.CreateInstance(typeof(FileList), LogManager.LogFolder);

        await Navigation.PushAsync(fileList);
    }

    private async void TapGestureRecognizer_ClearLogTapped(object sender, TappedEventArgs e)
    {
        bool confirmed = await DisplayAlertAsync("询问?", "确定要清除所有日志信息吗？", "是", "否");

        if (confirmed)
        {
            if (!(await PermissionHelper.CheckReadWritePermission(PermissionType.Write)))
            {
                await DisplayAlertAsync("提示", "无写入权限！", "确定");
                return;
            }

            try
            {
                string folder = LogManager.LogFolder;

                var files = new DirectoryInfo(folder).GetFiles();

                foreach(var file in files)
                {
                    file.Delete();
                }

                await DisplayAlertAsync("信息", "清除成功。", "确定");
            }
            catch (Exception ex)
            {
                LogManager.LogException(ex);

                await DisplayAlertAsync("清除日志失败！", ex.Message, "确定");
            }
        }
    }

    private async void TapGestureRecognizer_ProjectUrlTapped(object sender, TappedEventArgs e)
    {
        var options = new BrowserLaunchOptions()
        {
            LaunchMode = BrowserLaunchMode.SystemPreferred
        };

        await Browser.Default.OpenAsync(this.projectUrl, options);
    }

    private async void TapGestureRecognizer_ClearCacheTapped(object sender, TappedEventArgs e)
    {
        List<ListItemInfo> items = new List<ListItemInfo>();

        items.Add(new ListItemInfo() { Id = (int)CacheFolderType.Image,  Name = "图片" });
        items.Add(new ListItemInfo() { Id = (int)CacheFolderType.Audio,  Name = "音频" });

        var popup = new MultiSelectListItem("选择范围", items);

        popup.OnPromptConfirm += this.Popup_OnPromptConfirm;

        await this.ShowPopupAsync(popup, this.popupOptions);        
    }

    private async Task<bool> Popup_OnPromptConfirm(List<int?> ids)
    {
        if(!ids.HasValue())
        {
            await DisplayAlertAsync("提示", "请选择要清除的项。", "确定");
            return false;
        }

        bool confirmed = await DisplayAlertAsync("询问?", "确定要清除所选择的缓存吗？", "是", "否");

        if (confirmed)
        {
            CacheFolderType folderType = CacheFolderType.None;        
            
            foreach(int? id in ids)
            {
                if(id.HasValue)
                {
                    folderType = folderType | (CacheFolderType)id.Value;
                }
            }

            bool success = CacheManager.Clear(folderType);

            if (success)
            {
                await DisplayAlertAsync("信息", $"缓存已被清除。", "确定");
                return true;
            }
            else
            {
                await DisplayAlertAsync("信息", $"清除缓存失败！", "确定");
                return false;
            }
        }
        else
        {
            return false;
        }        
    }

    private async void TapGestureRecognizer_ExportSettingTapped(object sender, TappedEventArgs e)
    {
        if (!(await PermissionHelper.CheckReadWritePermission(PermissionType.Write)))
        {
            return;
        }

        string targetFileName = "EnglishLearning_setting.json";

        string settingFilePath = SettingManager.SettingFilePath;

        if (File.Exists(settingFilePath))
        {
            try
            {
                using (FileStream fs = File.OpenRead(settingFilePath))
                {
                    var res = await FileSaver.SaveAsync(targetFileName, fs, new CancellationToken());

                    if (res.IsSuccessful)
                    {
                        await DisplayAlertAsync("提示", "导出完成。", "确定");
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.LogException(ex);

                await DisplayAlertAsync("发生错误", ex.Message, "确定");
            }
        }
        else
        {
            await DisplayAlertAsync("提示", "配置文件不存在，无法导出！", "确定");
        }
    }

    private async void TapGestureRecognizer_ImportSettingTapped(object sender, TappedEventArgs e)
    {
        if (!(await PermissionHelper.CheckReadWritePermission(PermissionType.Read)))
        {
            return;
        }

        var result = await FilePicker.Default.PickAsync();

        if (result != null && result.FullPath != null)
        {
            string filePath = result.FullPath;

            try
            {
                string settingFilePath = SettingManager.SettingFilePath;

                if (File.Exists(settingFilePath))
                {
                    bool confirmed = await DisplayAlertAsync("询问?", "配置文件已存在，确认覆盖吗？", "是", "否");

                    if (confirmed)
                    {
                        try
                        {
                            File.Copy(filePath, settingFilePath, true);

                            await DisplayAlertAsync("提示", "导入完成。", "确定");
                        }
                        catch (Exception ex)
                        {
                            LogManager.LogException(ex);

                            await DisplayAlertAsync("发生错误", ex.Message, "确定");
                        }
                    }
                }
                else
                {
                    File.Copy(filePath, settingFilePath);

                    await DisplayAlertAsync("提示", "导入完成。", "确定");
                }
            }
            catch (Exception ex)
            {
                LogManager.LogException(ex);

                await DisplayAlertAsync("导入失败", ex.Message, "确定");
            }
        }
    }
}