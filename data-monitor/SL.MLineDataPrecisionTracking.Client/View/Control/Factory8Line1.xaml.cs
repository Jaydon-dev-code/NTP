using SL.MLineDataPrecisionTracking.Client.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SL.MLineDataPrecisionTracking.Client.View.Control
{
    /// <summary>
    /// Factory8Line1.xaml 的交互逻辑
    /// </summary>
    [ViewLinkServerInfoAttribute(
   serverNames: new string[] { "Factory8Line1MeasurePushService" },
   header: "订单",
   icon: "Resources\\Image\\ProductionRecord.png",
   MatchMode = ViewMatchMode.Any
)]
    public partial class Factory8Line1 : UserControl
    {
        public Factory8Line1()
        {
            InitializeComponent();
        }
    }
}
