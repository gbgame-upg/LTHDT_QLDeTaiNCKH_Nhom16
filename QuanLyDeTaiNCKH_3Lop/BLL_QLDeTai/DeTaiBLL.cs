using System;
using System.Collections.Generic;
using System.Linq;
using DTO_QLDeTai;
using DAL_QLDeTai;

namespace BLL_QLDeTai
{
    public class DeTaiBLL
    {
        private DeTaiDAL deTaiDAL;

        public DeTaiBLL()
        {
            deTaiDAL = new DeTaiDAL();
        }

        // ═══════════════════════════════════════════════════════
        // VALIDATION VÀ METHODS
        // ═══════════════════════════════════════════════════════

        public bool KiemTraMaDeTaiHopLe(string maDeTai)
        {
            return !string.IsNullOrWhiteSpace(maDeTai) &&
                   maDeTai.Length == 5 &&
                   maDeTai.ToUpper().StartsWith("DT") &&
                   int.TryParse(maDeTai.Substring(2), out _);
        }

        public bool KiemTraMaSinhVienHopLe(string maSV)
        {
            return !string.IsNullOrWhiteSpace(maSV) &&
                   maSV.Length == 5 &&
                   maSV.ToUpper().StartsWith("SV") &&
                   int.TryParse(maSV.Substring(2), out _);
        }

        public bool KiemTraMaGiaoVienHopLe(string maGV)
        {
            return !string.IsNullOrWhiteSpace(maGV) &&
                   maGV.Length == 5 &&
                   maGV.ToUpper().StartsWith("GV") &&
                   int.TryParse(maGV.Substring(2), out _);
        }

        public string TaoMaDeTaiTuDong(List<DeTaiDTO> danhSachDeTai)
        {
            int maxStt = 0;
            foreach (var deTai in danhSachDeTai)
            {
                if (int.TryParse(deTai.MaDeTai.Substring(2), out int stt))
                {
                    if (stt > maxStt) maxStt = stt;
                }
            }
            return $"DT{(maxStt + 1):000}";
        }

        public bool KiemTraMaDeTaiTonTai(List<DeTaiDTO> danhSachDeTai, string maDeTai)
        {
            return danhSachDeTai.Any(dt => dt.MaDeTai.Equals(maDeTai, StringComparison.OrdinalIgnoreCase));
        }

        // ═══════════════════════════════════════════════════════
        // TÍNH TOÁN KINH PHÍ
        // ═══════════════════════════════════════════════════════

        public double TinhKinhPhiSauTang(DeTaiDTO deTai)
        {
            return deTai.TinhKinhPhi() * deTai.HeSoTangKinhPhi;
        }

        public double TinhTongKinhPhi(DeTaiDTO deTai)
        {
            return TinhKinhPhiSauTang(deTai) + deTai.TinhHoTroNghienCuu();
        }

        public void TangKinhPhi10PhanTram(DeTaiDTO deTai)
        {
            deTai.HeSoTangKinhPhi = 1.10;
        }

        public void TangKinhPhi10PhanTramChoTatCa(List<DeTaiDTO> danhSachDeTai)
        {
            foreach (var deTai in danhSachDeTai)
            {
                TangKinhPhi10PhanTram(deTai);
            }
        }

        // ═══════════════════════════════════════════════════════
        // TÍNH TOÁN THỜI GIAN
        // ═══════════════════════════════════════════════════════

        public int TinhSoThangThucHien(DeTaiDTO deTai)
        {
            if (deTai.NgayBatDau >= deTai.NgayKetThuc)
                return 0;

            int soThang = (deTai.NgayKetThuc.Year - deTai.NgayBatDau.Year) * 12 +
                         deTai.NgayKetThuc.Month - deTai.NgayBatDau.Month;

            if (deTai.NgayKetThuc.Day < deTai.NgayBatDau.Day)
                soThang--;

            return Math.Max(soThang, 1);
        }

        public int TinhSoNgayThucHien(DeTaiDTO deTai)
        {
            if (deTai.NgayBatDau >= deTai.NgayKetThuc)
                return 0;
            return (deTai.NgayKetThuc - deTai.NgayBatDau).Days;
        }

        // ═══════════════════════════════════════════════════════
        // TRẠNG THÁI ĐỀ TÀI
        // ═══════════════════════════════════════════════════════

        public bool DaHoanThanh(DeTaiDTO deTai)
        {
            return DateTime.Now > deTai.NgayKetThuc;
        }

        public bool DangThucHien(DeTaiDTO deTai)
        {
            return DateTime.Now >= deTai.NgayBatDau && DateTime.Now <= deTai.NgayKetThuc;
        }

        public string LayTrangThaiThucHien(DeTaiDTO deTai)
        {
            if (DateTime.Now < deTai.NgayBatDau)
                return "CHUA BAT DAU";
            else if (DateTime.Now > deTai.NgayKetThuc)
                return "DA HOAN THANH";
            else
                return "DANG THUC HIEN";
        }

        // ═══════════════════════════════════════════════════════
        // TÌM KIẾM VÀ LỌC
        // ═══════════════════════════════════════════════════════

        public List<DeTaiDTO> TimKiemTheoMa(List<DeTaiDTO> danhSachDeTai, string tuKhoa)
        {
            return danhSachDeTai.Where(dt => dt.MaDeTai.ToLower().Contains(tuKhoa.ToLower())).ToList();
        }

        public List<DeTaiDTO> TimKiemTheoTen(List<DeTaiDTO> danhSachDeTai, string tuKhoa)
        {
            return danhSachDeTai.Where(dt => dt.TenDeTai.ToLower().Contains(tuKhoa.ToLower())).ToList();
        }

        public List<DeTaiDTO> TimKiemTheoGiangVien(List<DeTaiDTO> danhSachDeTai, string tuKhoa)
        {
            return danhSachDeTai.Where(dt => dt.GiangVienHuongDan.HoTen.ToLower().Contains(tuKhoa.ToLower())).ToList();
        }

        public List<DeTaiDTO> TimKiemTheoSinhVien(List<DeTaiDTO> danhSachDeTai, string tuKhoa)
        {
            return danhSachDeTai.Where(dt => dt.SinhVienChuTri.HoTen.ToLower().Contains(tuKhoa.ToLower())).ToList();
        }

        public List<DeTaiDTO> LocDeTaiKinhPhiTren10Trieu(List<DeTaiDTO> danhSachDeTai)
        {
            return danhSachDeTai.Where(dt => dt.TinhKinhPhi() > 10000000).ToList();
        }

        public List<DeTaiDTO> LocDeTaiLyThuyetApDungThucTe(List<DeTaiDTO> danhSachDeTai)
        {
            return danhSachDeTai
                .OfType<DeTaiLyThuyetDTO>()
                .Where(dt => dt.ApDungThucTe)
                .Cast<DeTaiDTO>()
                .ToList();
        }

        public List<DeTaiDTO> LocDeTaiKhaoSatHon100Cau(List<DeTaiDTO> danhSachDeTai)
        {
            return danhSachDeTai
                .OfType<DeTaiKinhTeDTO>()
                .Where(dt => dt.SoCauHoiKhaoSat > 100)
                .Cast<DeTaiDTO>()
                .ToList();
        }

        public List<DeTaiDTO> LocDeTaiThoiGianTren4Thang(List<DeTaiDTO> danhSachDeTai)
        {
            return danhSachDeTai.Where(dt => TinhSoThangThucHien(dt) > 4).ToList();
        }

        // ═══════════════════════════════════════════════════════
        // THỐNG KÊ
        // ═══════════════════════════════════════════════════════

        public Dictionary<string, int> ThongKeDeTaiTheoTrangThai(List<DeTaiDTO> danhSachDeTai)
        {
            return new Dictionary<string, int>
            {
                {"CHUA BAT DAU", danhSachDeTai.Count(dt => LayTrangThaiThucHien(dt) == "CHUA BAT DAU")},
                {"DANG THUC HIEN", danhSachDeTai.Count(dt => LayTrangThaiThucHien(dt) == "DANG THUC HIEN")},
                {"DA HOAN THANH", danhSachDeTai.Count(dt => LayTrangThaiThucHien(dt) == "DA HOAN THANH")}
            };
        }

        public double TinhTongKinhPhiTruocTang(List<DeTaiDTO> danhSachDeTai)
        {
            return danhSachDeTai.Sum(dt => dt.TinhKinhPhi());
        }

        public double TinhTongKinhPhiSauTang(List<DeTaiDTO> danhSachDeTai)
        {
            return danhSachDeTai.Sum(dt => TinhKinhPhiSauTang(dt));
        }

        public double TinhTongHoTroNghienCuu(List<DeTaiDTO> danhSachDeTai)
        {
            return danhSachDeTai.Sum(dt => dt.TinhHoTroNghienCuu());
        }

        // ═══════════════════════════════════════════════════════
        // ĐỌC/GHI DỮ LIỆU
        // ═══════════════════════════════════════════════════════

        public List<DeTaiDTO> DocDuLieuTuXML(string duongDan)
        {
            return deTaiDAL.DocDuLieuTuXML(duongDan);
        }

        public void GhiDuLieuVaoXML(string duongDan, List<DeTaiDTO> danhSachDeTai)
        {
            deTaiDAL.GhiDuLieuVaoXML(duongDan, danhSachDeTai);
        }
    }
}