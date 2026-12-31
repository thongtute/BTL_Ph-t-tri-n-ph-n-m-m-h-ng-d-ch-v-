namespace Model
{
    public class ThongBaoModel
    {
        public int MaTB { get; set; }
        public string LoaiThongBao { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
        public int? MaDoiTuong { get; set; }
        public DateTime ThoiGian { get; set; }
        public bool DaDoc { get; set; }
    }

    public class BienDongModel
    {
        public int MaMatHang { get; set; }
        public decimal SoLuong { get; set; }
        public int SoCon { get; set; }
    }
}
