using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SL.MLineDataPrecisionTracking.Client.Http;
using SL.MLineDataPrecisionTracking.Models.Domain;
using SL.MLineDataPrecisionTracking.Models.Dtos.Mes;
using SL.MLineDataPrecisionTracking.Models.Entities.Mes;
using SL.MLineDataPrecisionTracking.Models.Enum;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace SL.MLineDataPrecisionTracking.Client.ViewModel.Control
{
    /// <summary>
    /// MES 工单列表 ViewModel：时间范围/工单号模糊查询、分页、状态切换、删除（二次确认）
    /// </summary>
    public partial class MesOrderListViewModel : ObservableObject
    {
        private readonly MesOrderApi _mesOrderApi;

        /// <summary>
        /// 当前页工单集合
        /// </summary>
        public ObservableCollection<Tb_MesOrder> Orders { get; } =
            new ObservableCollection<Tb_MesOrder>();

        /// <summary>
        /// 分页状态
        /// </summary>
        public PaginationPage PaginationPages { get; } = new PaginationPage();

        /// <summary>
        /// 每页条数选项
        /// </summary>
        public ObservableCollection<int> PageSoure { get; } =
            new ObservableCollection<int> { 20, 50, 100 };

        private string _workOrderNoKeyword;

        /// <summary>
        /// 工单号关键字（模糊）
        /// </summary>
        public string WorkOrderNoKeyword
        {
            get => _workOrderNoKeyword;
            set => SetProperty(ref _workOrderNoKeyword, value);
        }

        private DateTime? _queryStartDate;

        /// <summary>
        /// 创建时间起（可空）
        /// </summary>
        public DateTime? QueryStartDate
        {
            get => _queryStartDate;
            set => SetProperty(ref _queryStartDate, value);
        }

        private DateTime? _queryEndDate;

        /// <summary>
        /// 创建时间止（可空，按结束当天整天包含）
        /// </summary>
        public DateTime? QueryEndDate
        {
            get => _queryEndDate;
            set => SetProperty(ref _queryEndDate, value);
        }

        public MesOrderListViewModel(MesOrderApi mesOrderApi)
        {
            _mesOrderApi = mesOrderApi;
            PaginationPages.PageIndex = 1;
            PaginationPages.DataCountPerPage = 20;
            _ = LoadAsync(1);
        }

        private async Task LoadAsync(int pageIndex)
        {
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }

            if (QueryStartDate.HasValue
                && QueryEndDate.HasValue
                && QueryStartDate.Value.Date > QueryEndDate.Value.Date)
            {
                HandyControl.Controls.MessageBox.Warning("起始时间不能大于结束时间！");
                return;
            }

            PaginationPages.PageIndex = pageIndex;

            var request = new MesOrderQueryRequestDto
            {
                WorkOrderNo = string.IsNullOrWhiteSpace(WorkOrderNoKeyword)
                    ? null
                    : WorkOrderNoKeyword.Trim(),
                StartTime = QueryStartDate?.Date,
                EndTime = QueryEndDate?.Date,
                PageNumber = PaginationPages.PageIndex,
                PageSize = PaginationPages.DataCountPerPage,
            };

            var result = await _mesOrderApi.QueryAsync(request);
            if (!result.IsSuccess || result.Data == null)
            {
                HandyControl.Controls.MessageBox.Warning(
                    $"查询失败：{result.Message ?? "未知错误"}"
                );
                return;
            }

            PaginationPages.MaxPageCount = result.Data.TotalPage;
            PaginationPages.TotalCount = result.Data.TotalCount;

            Orders.Clear();
            if (result.Data.List != null)
            {
                foreach (var order in result.Data.List)
                {
                    Orders.Add(order);
                }
            }

            // 删除/筛选后当前页可能已空，回退到上一页
            if (Orders.Count == 0
                && PaginationPages.TotalCount > 0
                && PaginationPages.PageIndex > 1)
            {
                var lastPage = Math.Max(
                    1,
                    (int)Math.Ceiling(
                        PaginationPages.TotalCount
                            / (double)PaginationPages.DataCountPerPage
                    )
                );
                if (PaginationPages.PageIndex > lastPage)
                {
                    await LoadAsync(lastPage);
                }
            }
        }

        private IAsyncRelayCommand _queryCommand;

        /// <summary>
        /// 按条件查询（回到第 1 页）
        /// </summary>
        public IAsyncRelayCommand QueryCommand
        {
            get
            {
                _queryCommand ??= new AsyncRelayCommand(() => LoadAsync(1));
                return _queryCommand;
            }
        }

        private IAsyncRelayCommand _refreshCommand;

        /// <summary>
        /// 刷新当前页
        /// </summary>
        public IAsyncRelayCommand RefreshCommand
        {
            get
            {
                _refreshCommand ??= new AsyncRelayCommand(
                    () => LoadAsync(PaginationPages.PageIndex)
                );
                return _refreshCommand;
            }
        }

        private IAsyncRelayCommand _pageUpdatedCommand;

        /// <summary>
        /// 翻页
        /// </summary>
        public IAsyncRelayCommand PageUpdatedCommand
        {
            get
            {
                _pageUpdatedCommand ??= new AsyncRelayCommand(
                    () => LoadAsync(PaginationPages.PageIndex)
                );
                return _pageUpdatedCommand;
            }
        }

        private IAsyncRelayCommand<Tb_MesOrder> _toggleStatusCommand;

        /// <summary>
        /// 切换订单状态（待执行 ↔ 执行中），先调 API 落库，成功后再刷新
        /// </summary>
        public IAsyncRelayCommand<Tb_MesOrder> ToggleStatusCommand
        {
            get
            {
                _toggleStatusCommand ??= new AsyncRelayCommand<Tb_MesOrder>(ToggleStatusAsync);
                return _toggleStatusCommand;
            }
        }

        private async Task ToggleStatusAsync(Tb_MesOrder order)
        {
            if (order == null)
            {
                return;
            }

            var targetStatus = order.Status == 0 ? 1 : 0;
            var result = await _mesOrderApi.SetStatusAsync(order.WorkOrderNo, targetStatus);
            if (!result.IsSuccess)
            {
                HandyControl.Controls.MessageBox.Show(
                    $"状态切换失败：{result.Message}",
                    "错误"
                );
                return;
            }

            await LoadAsync(PaginationPages.PageIndex);
        }

        private IAsyncRelayCommand<Tb_MesOrder> _deleteCommand;

        /// <summary>
        /// 删除工单（二次确认后调 API）
        /// </summary>
        public IAsyncRelayCommand<Tb_MesOrder> DeleteCommand
        {
            get
            {
                _deleteCommand ??= new AsyncRelayCommand<Tb_MesOrder>(DeleteAsync);
                return _deleteCommand;
            }
        }

        private async Task DeleteAsync(Tb_MesOrder order)
        {
            if (order == null)
            {
                return;
            }

            if (order.Status == MesOrderStatusEnum.Executing)
            {
                HandyControl.Controls.MessageBox.Warning(
                    "执行中工单不能删除，请先改为待执行。"
                );
                return;
            }

            var confirm = HandyControl.Controls.MessageBox.Show(
                $"确定要删除工单 \"{order.WorkOrderNo}\" 吗？删除后不可恢复。",
                "确认删除",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning
            );

            if (confirm != System.Windows.MessageBoxResult.Yes)
            {
                return;
            }

            var result = await _mesOrderApi.DeleteAsync(order.WorkOrderNo);
            if (!result.IsSuccess)
            {
                HandyControl.Controls.MessageBox.Show(
                    $"删除失败：{result.Message}",
                    "错误"
                );
                return;
            }

            HandyControl.Controls.MessageBox.Success("删除成功！");
            await LoadAsync(PaginationPages.PageIndex);
        }
    }
}
