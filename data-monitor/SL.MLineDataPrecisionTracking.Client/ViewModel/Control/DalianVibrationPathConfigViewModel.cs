using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SL.MLineDataPrecisionTracking.Client.Http;
using SL.MLineDataPrecisionTracking.Models.Entities;
using System;
using System.IO;
using System.Threading.Tasks;

namespace SL.MLineDataPrecisionTracking.Client.ViewModel.Control
{
    /// <summary>
    /// 振动采集路径配置 ViewModel：选择数据根目录并保存到数据库
    /// 目录结构：{BasePath}\{yyyy-MM}\{M-d}.xlsx
    /// </summary>
    public partial class DalianVibrationPathConfigViewModel : ObservableObject
    {
        /// <summary>
        /// 与 Dalian_Vibration 服务类名一致
        /// </summary>
        private const string ServiceId = "Dalian_Vibration";

        private readonly DeviceCollectionConfigApi _deviceCollectionConfigApi;

        private string _basePath;
        public string BasePath
        {
            get => _basePath;
            set
            {
                if (SetProperty(ref _basePath, value))
                {
                    OnPropertyChanged(nameof(PreviewPath));
                }
            }
        }

        /// <summary>
        /// 当日文件路径预览
        /// </summary>
        public string PreviewPath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(BasePath))
                {
                    return "（选择目录后显示今日文件路径预览）";
                }
                var now = DateTime.Now;
                return Path.Combine(
                    BasePath,
                    now.ToString("yyyy-MM"),
                    now.ToString("M-d") + ".xlsx"
                );
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        private AsyncRelayCommand _loadCommand;
        public AsyncRelayCommand LoadCommand
        {
            get
            {
                if (_loadCommand == null)
                {
                    _loadCommand = new AsyncRelayCommand(LoadAsync);
                }
                return _loadCommand;
            }
        }

        private RelayCommand _browseCommand;
        public IRelayCommand BrowseCommand
        {
            get
            {
                if (_browseCommand == null)
                {
                    _browseCommand = new RelayCommand(Browse);
                }
                return _browseCommand;
            }
        }

        private AsyncRelayCommand _saveCommand;
        public AsyncRelayCommand SaveCommand
        {
            get
            {
                if (_saveCommand == null)
                {
                    _saveCommand = new AsyncRelayCommand(SaveAsync);
                }
                return _saveCommand;
            }
        }

        public DalianVibrationPathConfigViewModel(
            DeviceCollectionConfigApi deviceCollectionConfigApi
        )
        {
            _deviceCollectionConfigApi = deviceCollectionConfigApi;
        }

        async Task LoadAsync()
        {
            IsLoading = true;
            try
            {
                var result = await _deviceCollectionConfigApi.GetPathConfigAsync(ServiceId);
                if (result.IsSuccess)
                {
                    BasePath = result.Data?.BasePath ?? string.Empty;
                }
                else
                {
                    HandyControl.Controls.MessageBox.Error(result.Message);
                }
            }
            catch (Exception ex)
            {
                HandyControl.Controls.MessageBox.Error($"加载路径配置失败: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        void Browse()
        {
            // .NET Framework WPF 无内置目录选择对话框，使用 WinForms FolderBrowserDialog
            using (var dialog = new System.Windows.Forms.FolderBrowserDialog())
            {
                dialog.Description = "请选择振动数据Excel所在根目录（其下包含 yyyy-MM 年月文件夹）";
                dialog.ShowNewFolderButton = false;
                if (!string.IsNullOrWhiteSpace(BasePath) && Directory.Exists(BasePath))
                {
                    dialog.SelectedPath = BasePath;
                }

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    BasePath = dialog.SelectedPath;
                }
            }
        }

        async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(BasePath))
            {
                HandyControl.Controls.MessageBox.Warning("请先选择数据根目录");
                return;
            }
            if (!Directory.Exists(BasePath))
            {
                HandyControl.Controls.MessageBox.Warning($"目录不存在: {BasePath}");
                return;
            }

            IsLoading = true;
            try
            {
                var config = new Tb_DataCollectionPathConfig
                {
                    ServiceId = ServiceId,
                    BasePath = BasePath.Trim(),
                    LastOperator = Environment.UserName,
                    Remark = "客户端目录选择",
                };

                var result = await _deviceCollectionConfigApi.SavePathConfigAsync(config);
                if (result.IsSuccess)
                {
                    HandyControl.Controls.MessageBox.Success("保存成功！");
                }
                else
                {
                    HandyControl.Controls.MessageBox.Error(result.Message);
                }
            }
            catch (Exception ex)
            {
                HandyControl.Controls.MessageBox.Error($"保存路径配置失败: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
