using System;
using System.Collections.Generic;

namespace IDExpress_25May2025.Entities
{
    public partial class ThongTinLienLac
    {
        public int Id { get; set; }
        public string Ten { get; set; } = null!;
        public string Gmail { get; set; } = null!;
        public string Sdt { get; set; } = null!;
        public string DiaChi { get; set; } = null!;
    }
}
