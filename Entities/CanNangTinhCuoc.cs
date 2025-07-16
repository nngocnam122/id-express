using System;
using System.Collections.Generic;

namespace IDExpress_25May2025.Entities
{
    public partial class CanNangTinhCuoc
    {
        public int Id { get; set; }
        public int CanNang { get; set; }
        public int ChieuDai { get; set; }
        public int ChieuRong { get; set; }
        public int ChieuCao { get; set; }
        public double TheTich { get; set; }
        public int ThanhTien { get; set; }
        public string HangVc { get; set; } = null!;
        public int GiaCuoc { get; set; }
    }
}
