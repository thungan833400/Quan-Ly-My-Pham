#nullable disable
using System.Collections.Generic;

namespace QuanLyMyPham_DTO
{
    public class KhachHangDTO
    {
        public string MaKH { get; set; }
        public string TenKH { get; set; }
        public string SoDT { get; set; }
        public List<MatHangDTO> SanPhamMua { get; set; }

        public KhachHangDTO()
        {
            SanPhamMua = new List<MatHangDTO>();
        }
    }
}