using SL.MLineDataPrecisionTracking.Client.Common;
using SL.MLineDataPrecisionTracking.Client.ViewModel.Control;
using System.Windows.Controls;

namespace SL.MLineDataPrecisionTracking.Client.View.Control
{
    /// <summary>
    /// DalianVibrationPathConfig.xaml 的交互逻辑
    /// 大连振动 accd（Access）数据库文件选择
    /// </summary>
    [ViewLinkServerInfoAttribute(
        serverNames: new string[] { "Dalian_Vibration" },
        header: "振动采集路径",
        icon: "Resources\\Image\\ProductionRecord.png",
        MatchMode = ViewMatchMode.Any
    )]
    public partial class DalianVibrationPathConfig : UserControl
    {
        public DalianVibrationPathConfig(
            DalianVibrationPathConfigViewModel dalianVibrationPathConfigViewModel
        )
        {
            this.DataContext = dalianVibrationPathConfigViewModel;
            InitializeComponent();

            Loaded += DalianVibrationPathConfig_Loaded;
        }

        private async void DalianVibrationPathConfig_Loaded(
            object sender,
            System.Windows.RoutedEventArgs e
        )
        {
            if (DataContext is DalianVibrationPathConfigViewModel vm)
            {
                await vm.LoadCommand.ExecuteAsync(null);
            }
        }
    }
}
