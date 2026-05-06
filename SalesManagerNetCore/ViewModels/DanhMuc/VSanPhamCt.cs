using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalesManagerNetCore.ViewModels.DanhMuc
{
    public class VSanPhamCt
    {
        public string MaMh { get; set; }
        public string MaSp { get; set; }
        public string TenSp { get; set; }
        public decimal Gia { get; set; }
        public List<VColorItem> Color { get; set; }
        public List<string> Size { get; set; }
    }
}
