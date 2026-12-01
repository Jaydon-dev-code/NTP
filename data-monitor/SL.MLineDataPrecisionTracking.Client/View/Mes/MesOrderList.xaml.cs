using System.Windows.Controls;
using Autofac;
using SL.MLineDataPrecisionTracking.Client.ViewModel.Control;

namespace SL.MLineDataPrecisionTracking.Client.View.Mes
{
    /// <summary>
    /// MES 生产工单列表控件
    /// </summary>
    public partial class MesOrderList : UserControl
    {
        public MesOrderList()
        {
            DataContext = App.Container.Resolve<MesOrderListViewModel>();
            InitializeComponent();
        }

        /// <summary>
        /// 每页条数变更后按当前页重新查询（TwoWay 绑定已更新 DataCountPerPage）
        /// </summary>
        private void PageSizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
            {
                return;
            }

            if (DataContext is MesOrderListViewModel vm)
            {
                _ = vm.PageUpdatedCommand.ExecuteAsync(null);
            }
        }
    }
}
