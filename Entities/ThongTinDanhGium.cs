using System;
using System.Collections.Generic;

namespace IDExpress_25May2025.Entities
{
    public partial class ThongTinDanhGium
    {
        public int Id { get; set; }
        public string Ten { get; set; } = null!;
        public string Avatar { get; set; } = null!;
        public string ChucDanh { get; set; } = null!;
        public string NoiDung { get; set; } = null!;
    }
}
