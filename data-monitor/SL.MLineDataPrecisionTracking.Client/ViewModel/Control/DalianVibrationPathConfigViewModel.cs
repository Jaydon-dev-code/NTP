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
    /// 振动采集路径配置 ViewModel：选择 accd（Access）数据库文件并保存到数据库，
    /// 保存成功后自动调用接口重启「大连振动」服务使配置生效
    /// </summary>
    public partial class DalianVibrationPathConfigViewModel : ObservableObject
    {
        /// <summary>
        /// 与 Dalian_Vibration 服务类名一致（重启接口按此 ServiceId 定位服务）
        /// </summary>
        private const string ServiceId = "Dalian_Vibration";

        private readonly DeviceCollectionConfigApi _deviceCollectionConfigApi;
        private readonly ServiceApi _serviceApi;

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
        /// 已选数据库文件路径
        /// </summary>
        public string PreviewPath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(BasePath))
                {
                    return "（选择数据库文件后显示文件路径）";
                }
                return BasePath;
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
            DeviceCollectionConfigApi deviceCollectionConfigApi,
            ServiceApi serviceApi
        )
        {
            _deviceCollectionConfigApi = deviceCollectionConfigApi;
            _serviceApi = serviceApi;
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
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "选择 accd（Access）数据库文件",
                Filter = "Access数据库 (*.accdb;*.mdb)|*.accdb;*.mdb|所有文件 (*.*)|*.*",
                CheckFileExists = true,
            };
            if (!string.IsNullOrWhiteSpace(BasePath) && File.Exists(BasePath))
            {
                dialog.FileName = BasePath;
            }

            if (dialog.ShowDialog() == true)
            {
                BasePath = dialog.FileName;
            }
        }

        async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(BasePath))
            {
                HandyControl.Controls.MessageBox.Warning("请先选择数据库文件");
                return;
            }
            if (!File.Exists(BasePath))
            {
                HandyControl.Controls.MessageBox.Warning($"文件不存在: {BasePath}");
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
                    Remark = "客户端文件选择",
                };

                var result = await _deviceCollectionConfigApi.SavePathConfigAsync(config);
                if (!result.IsSuccess)
                {
                    HandyControl.Controls.MessageBox.Error(result.Message);
                    return;
                }

                var restartResult = await _serviceApi.RestartServiceAsync(ServiceId);
                if (restartResult.IsSuccess)
                {
                    HandyControl.Controls.MessageBox.Success("保存成功，「大连振动」服务已自动重启！");
                }
                else
                {
                    HandyControl.Controls.MessageBox.Warning(
                        $"配置已保存，但自动重启服务失败: {restartResult.Message}"
                    );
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
