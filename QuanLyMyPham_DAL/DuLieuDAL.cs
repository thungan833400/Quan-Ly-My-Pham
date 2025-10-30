#nullable disable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using QuanLyMyPham_DTO; 

namespace QuanLyMyPham_DAL
{
    public class DuLieuDAL
    {
        private string filePath = @"..//..//..//DuLieuQuanLy.xml";

        // Đọc toàn bộ sản phẩm
        public List<SanPhamDTO> LoadSanPhams()
        {
            XDocument doc = XDocument.Load(filePath);

            List<SanPhamDTO> dsSanPham = new List<SanPhamDTO>();

            foreach (var spElement in doc.Root.Element("DanhSachSanPham").Elements("SanPham"))
            {
                string loai = spElement.Element("Loai").Value;
                SanPhamDTO sp = null;

                switch (loai)
                {
                    case "ChamSocDa":
                        sp = new ChamSocDaDTO
                        {
                            LoaiDaPhuHop = spElement.Element("LoaiDaPhuHop")?.Value,
                            CongDung = spElement.Element("CongDung")?.Value
                        };
                        break;
                    case "TrangDiem":
                        sp = new TrangDiemDTO
                        {
                            LoaiTrangDiem = spElement.Element("LoaiTrangDiem")?.Value,
                            MauSac = spElement.Element("MauSac")?.Value
                        };
                        break;
                    case "ChongNang":
                        sp = new ChongNangDTO
                        {
                            SPF = spElement.Element("SPF")?.Value,
                            LoaiKem = spElement.Element("LoaiKem")?.Value
                        };
                        break;
                }

                if (sp != null)
                {
                    sp.MaSP = spElement.Element("MaSP").Value;
                    sp.TenSP = spElement.Element("TenSP").Value;
                    sp.TrongLuong = int.Parse(spElement.Element("TrongLuong").Value);
                    sp.GiaBan = decimal.Parse(spElement.Element("GiaBan").Value);
                    sp.XuatXu = spElement.Element("XuatXu").Value;
                    sp.NgaySX = DateTime.ParseExact(spElement.Element("NgaySX").Value, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    dsSanPham.Add(sp);
                }
            }
            return dsSanPham;
        }

        // Đọc toàn bộ khách hàng
        public List<KhachHangDTO> LoadKhachHangs()
        {
            XDocument doc = XDocument.Load(filePath);
            return (from kh in doc.Root.Element("DanhSachKhachHang").Elements("KhachHang")
                    select new KhachHangDTO
                    {
                        MaKH = kh.Element("MaKH").Value,
                        TenKH = kh.Element("TenKH").Value,
                        SoDT = kh.Element("SoDT").Value,
                        SanPhamMua = (from mh in kh.Element("SanPhamMua").Elements("MatHang")
                                      select new MatHangDTO
                                      {
                                          MaSP = mh.Attribute("MaSP").Value,
                                          SoLuong = int.Parse(mh.Attribute("SoLuong").Value),
                                          DonGia = decimal.Parse(mh.Attribute("DonGia").Value)
                                      }).ToList()
                    }).ToList();
        }

        // Lưu toàn bộ dữ liệu (ghi đè)
        public void SaveData(List<SanPhamDTO> dsSanPham, List<KhachHangDTO> dsKhachHang)
        {
            XDocument doc = new XDocument(
                new XElement("DuLieuQuanLy",
                    new XElement("DanhSachSanPham",
                        from sp in dsSanPham
                        select new XElement("SanPham",
                            new XElement("Loai", sp.GetType().Name.Replace("DTO", "")),
                            new XElement("MaSP", sp.MaSP),
                            new XElement("TenSP", sp.TenSP),
                            new XElement("TrongLuong", sp.TrongLuong),
                            new XElement("GiaBan", sp.GiaBan),
                            new XElement("XuatXu", sp.XuatXu),
                            new XElement("NgaySX", sp.NgaySX.ToString("yyyy-MM-dd")),
                            // Thuộc tính riêng
                            (sp is ChamSocDaDTO csd) ? new XElement("LoaiDaPhuHop", csd.LoaiDaPhuHop) : null,
                            (sp is ChamSocDaDTO csd2) ? new XElement("CongDung", csd2.CongDung) : null,
                            (sp is TrangDiemDTO td) ? new XElement("LoaiTrangDiem", td.LoaiTrangDiem) : null,
                            (sp is TrangDiemDTO td2) ? new XElement("MauSac", td2.MauSac) : null,
                            (sp is ChongNangDTO cn) ? new XElement("SPF", cn.SPF) : null,
                            (sp is ChongNangDTO cn2) ? new XElement("LoaiKem", cn2.LoaiKem) : null
                        )
                    ),
                    new XElement("DanhSachKhachHang",
                        from kh in dsKhachHang
                        select new XElement("KhachHang",
                            new XElement("MaKH", kh.MaKH),
                            new XElement("TenKH", kh.TenKH),
                            new XElement("SoDT", kh.SoDT),
                            new XElement("SanPhamMua",
                                from mh in kh.SanPhamMua
                                select new XElement("MatHang",
                                    new XAttribute("MaSP", mh.MaSP),
                                    new XAttribute("SoLuong", mh.SoLuong),
                                    new XAttribute("DonGia", mh.DonGia)
                                )
                            )
                        )
                    )
)
            );
            doc.Save(filePath);
        }
    }
}