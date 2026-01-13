using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.ViewModels
{
    public class MoveHistoryVM
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public List<MoveHistoryRowVM> Rows { get; set; }
    }
}