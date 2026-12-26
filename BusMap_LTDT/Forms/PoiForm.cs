using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using BusMap_LTDT.Routing;

namespace BusMap_LTDT.Forms
{
    // Lọc và tìm địa điểm (bệnh viện, trường học...). Cũng quyết định loại nào được vẽ trên bản đồ.
    // Giao diện nằm trong PoiForm.Designer.cs (mở bằng Visual Studio để chỉnh).
    public partial class PoiForm : Form
    {
        private List<Poi> all = new List<Poi>();
        private readonly List<Poi> shown = new List<Poi>();
        private readonly Action<HashSet<PoiKind>> onFilter;
        private readonly Action<Poi, int> onAction;            // 0 = xem trên bản đồ, 1 = đặt làm A, 2 = đặt làm B
        private readonly Dictionary<CheckBox, PoiKind> kindOf = new Dictionary<CheckBox, PoiKind>();
        private bool loading;

        public PoiForm(HashSet<PoiKind> filter, Action<HashSet<PoiKind>> onFilter, Action<Poi, int> onAction)
        {
            InitializeComponent();
            this.onFilter = onFilter;
            this.onAction = onAction;

            kindOf[chkHospital] = PoiKind.Hospital;
            kindOf[chkSchool] = PoiKind.School;
            kindOf[chkUniversity] = PoiKind.University;
            kindOf[chkMarket] = PoiKind.Market;
            kindOf[chkPark] = PoiKind.Park;
    }
    }
}
