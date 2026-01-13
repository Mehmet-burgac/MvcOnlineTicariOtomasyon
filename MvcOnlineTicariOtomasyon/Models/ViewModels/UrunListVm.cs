using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.ViewModels
{
    public class UrunListVm
    {
        public string UrunAdi { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public int Stok { get; set; }
        public string KategoriAd { get; set; }
        public string UrunAdres { get; set; }
        public string UrunGorsel { get; set; }
    }
}