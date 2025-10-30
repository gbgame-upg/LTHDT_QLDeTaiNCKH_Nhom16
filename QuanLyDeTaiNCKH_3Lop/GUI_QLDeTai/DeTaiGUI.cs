using BLL_QLDeTai;
using DTO_QLDeTai;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GUI_QLDeTai
{
    public class DeTaiGUI
    {
        private DeTaiBLL deTaiBLL;
        private List<DeTaiDTO> danhSachDeTai;

        public DeTaiGUI()
        {
            deTaiBLL = new DeTaiBLL();
            danhSachDeTai = new List<DeTaiDTO>();
        }

        // ═══════════════════════════════════════════════════════
        // HIỂN THỊ
        // ═══════════════════════════════════════════════════════

        public void XuatThongTinDeTai(DeTaiDTO deTai)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                              THONG TIN CHI TIET DE TAI                                            ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║  MA DE TAI    : {deTai.MaDeTai,-81} ║");
            Console.WriteLine($"║  TEN DE TAI   : {CatChuoi(deTai.TenDeTai, 81),-81} ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");

            int soThang = deTaiBLL.TinhSoThangThucHien(deTai);
            int soNgay = deTaiBLL.TinhSoNgayThucHien(deTai);
            string trangThai = deTaiBLL.LayTrangThaiThucHien(deTai);

            Console.WriteLine($"║  THOI GIAN    : {deTai.NgayBatDau:dd/MM/yyyy} → {deTai.NgayKetThuc:dd/MM/yyyy}  (Tong: {soThang,2} thang / {soNgay,3} ngay)                      ║");
            Console.WriteLine($"║  TRANG THAI   : {trangThai,-81} ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║  THONG TIN TAI CHINH                                                                               ║");
            Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");

            double kinhPhiGoc = deTai.TinhKinhPhi();
            double kinhPhiSauTang = deTaiBLL.TinhKinhPhiSauTang(deTai);
            double hoTro = deTai.TinhHoTroNghienCuu();
            double tongCong = deTaiBLL.TinhTongKinhPhi(deTai);

            Console.WriteLine($"║    • Kinh phi goc         : {kinhPhiGoc,20:N0} VND                                        ║");
            Console.WriteLine($"║    • He so tang           : {deTai.HeSoTangKinhPhi * 100,6:N0} %                                                     ║");
            Console.WriteLine($"║    • Kinh phi sau tang    : {kinhPhiSauTang,20:N0} VND                                        ║");
            Console.WriteLine($"║    • Ho tro nghien cuu    : {hoTro,20:N0} VND                                        ║");
            Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");
            Console.WriteLine($"║    ➤ TONG CONG            : {tongCong,20:N0} VND                                        ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║  SINH VIEN CHU TRI                                                                                 ║");
            Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");
            XuatThongTinSinhVien(deTai.SinhVienChuTri);
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║  GIANG VIEN HUONG DAN                                                                              ║");
            Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");
            XuatThongTinGiaoVien(deTai.GiangVienHuongDan);

            // Hiển thị thông tin đặc thù theo loại đề tài
            if (deTai is DeTaiLyThuyetDTO dtLT)
            {
                Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
                Console.WriteLine("║  CHI TIET LINH VUC: NGHIEN CUU LY THUYET                                                          ║");
                Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");
                Console.WriteLine($"║    • Ap dung thuc te      : {(dtLT.ApDungThucTe ? "Co" : "Khong"),-63} ║");
                Console.WriteLine($"║    • Loai nghien cuu      : {(dtLT.ApDungThucTe ? "Chuyen giao cong nghe" : "Nghien cuu ly thuyet"),-63} ║");
            }
            else if (deTai is DeTaiKinhTeDTO dtKT)
            {
                Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
                Console.WriteLine("║  CHI TIET LINH VUC: KINH TE                                                                        ║");
                Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");
                Console.WriteLine($"║    • So cau hoi khao sat  : {dtKT.SoCauHoiKhaoSat,-63} ║");
                Console.WriteLine($"║    • Muc ho tro           : {(dtKT.SoCauHoiKhaoSat > 100 ? "550 dong/cau" : "450 dong/cau"),-63} ║");
                Console.WriteLine("║    • Ho tro nghien cuu    : Co (Tu Interface IPhiHoTroNghienCuu)                                  ║");
            }
            else if (deTai is DeTaiCongNgheDTO dtCN)
            {
                string mucHoTro = dtCN.MoiTruong?.ToLower() == "mobile" ? "1,000,000 VND" :
                                 dtCN.MoiTruong?.ToLower() == "web" ? "800,000 VND" : "500,000 VND";
                Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
                Console.WriteLine("║  CHI TIET LINH VUC: CONG NGHE                                                                      ║");
                Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");
                Console.WriteLine($"║    • Moi truong trien khai: {dtCN.MoiTruong?.ToUpper(),-62} ║");
                Console.WriteLine($"║    • Muc ho tro           : {mucHoTro,-63} ║");
                Console.WriteLine("║    • Ho tro nghien cuu    : Co (Tu Interface IPhiHoTroNghienCuu)                                  ║");
            }

            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
        }

        public void XuatTomTatDeTai(DeTaiDTO deTai)
        {
            bool daHoanThanh = deTaiBLL.DaHoanThanh(deTai);
            bool dangThucHien = deTaiBLL.DangThucHien(deTai);
            string trangThaiKyHieu = daHoanThanh ? "[✓]" : (dangThucHien ? "[~]" : "[ ]");
            string maVaTT = $"{trangThaiKyHieu} {deTai.MaDeTai}";
            string tenRutGon = CatChuoi(deTai.TenDeTai, 40);
            int soThang = deTaiBLL.TinhSoThangThucHien(deTai);
            double tongKinhPhi = deTaiBLL.TinhTongKinhPhi(deTai);

            Console.WriteLine($"║ {maVaTT,-10} │ {tenRutGon,-40} │ {soThang,3} thang   │ {tongKinhPhi,14:N0} VND ║");
        }

        private void XuatThongTinSinhVien(SinhVienDTO sv)
        {
            Console.WriteLine($"║    • Ma so    : {sv.MaSo,-8}   • Ho ten: {CatChuoi(sv.HoTen, 30),-30}   • Khoa: {CatChuoi(sv.Khoa, 20),-20} ║");
        }

        private void XuatThongTinGiaoVien(GiaoVienDTO gv)
        {
            Console.WriteLine($"║    • Ma so    : {gv.MaSo,-8}   • Ho ten: {CatChuoi(gv.HoTen, 30),-30}   • Khoa: {CatChuoi(gv.Khoa, 20),-20} ║");
        }

        public void XuatDanhSachDeTai()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                    DANH SACH TAT CA DE TAI                                        ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");

            if (danhSachDeTai.Count == 0)
            {
                Console.WriteLine("║  Danh sach trong! Vui long them de tai truoc.                                                     ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
                return;
            }

            Console.WriteLine("║ [TT] MaDT  │ Ten De Tai                               │  Thoi Gian │  Tong Kinh Phi ║");
            Console.WriteLine("╠════════════╪══════════════════════════════════════════╪════════════╪════════════════╣");

            foreach (var deTai in danhSachDeTai)
            {
                XuatTomTatDeTai(deTai);
            }

            Console.WriteLine("╠════════════╧══════════════════════════════════════════╧════════════╧════════════════╣");
            Console.WriteLine($"║  TONG CONG: {danhSachDeTai.Count,3} de tai                                                                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
        }

        private string CatChuoi(string chuoi, int doDai)
        {
            if (string.IsNullOrEmpty(chuoi))
                return "";
            if (chuoi.Length <= doDai)
                return chuoi;
            return chuoi.Substring(0, doDai - 3) + "...";
        }

        // ═══════════════════════════════════════════════════════
        // XỬ LÝ NGHIỆP VỤ
        // ═══════════════════════════════════════════════════════

        public void DocDuLieuTuXML(string duongDan)
        {
            try
            {
                danhSachDeTai = deTaiBLL.DocDuLieuTuXML(duongDan);
                Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine("║                                 BAT DAU DOC DU LIEU TU FILE XML                                    ");
                Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine($"║    Doc thanh cong {danhSachDeTai.Count} de tai tu file XML!                                                       ");
                Console.WriteLine($"║    File: {duongDan,-81} ");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════");
            }
            catch (Exception ex)
            {
                Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════════════════════════════");
                Console.WriteLine($"║    LOI: {ex.Message,-90} ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════");
            }
        }

        public void GhiDuLieuVaoXML(string duongDan)
        {
            try
            {
                deTaiBLL.GhiDuLieuVaoXML(duongDan, danhSachDeTai);
                Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                            GHI DU LIEU VAO FILE XML THANH CONG!                                   ║");
                Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
                Console.WriteLine($"║    Da luu {danhSachDeTai.Count} de tai vao file: {duongDan,-54} ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
            }
            catch (Exception ex)
            {
                Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine($"║    LOI: {ex.Message,-90} ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
            }
        }
        //*****************************************************************************************************************************************************************


        public void ThemDeTaiTuBanPhim()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                  THEM MOI DE TAI TU BAN PHIM                                       ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");

            string maDeTai = deTaiBLL.TaoMaDeTaiTuDong(danhSachDeTai);
            Console.WriteLine($"║  → Ma de tai moi duoc tao tu dong: {maDeTai,-60} ║");
            Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");

            Console.Write("║  Nhap ten de tai: ");
            string tenDeTai = Console.ReadLine();

            DateTime ngayBatDau;
            while (true)
            {
                Console.Write("║  Nhap ngay bat dau (yyyy-MM-dd): ");
                string input = Console.ReadLine();
                if (DateTime.TryParseExact(input, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out ngayBatDau))
                {
                    if (ngayBatDau > DateTime.Now)
                    {
                        Console.WriteLine("║    Loi: Ngay bat dau khong duoc lon hon ngay hien tai!");
                        continue;
                    }
                    break;
                }
                Console.WriteLine("║    Loi: Dinh dang ngay khong hop le. Vui long nhap lai.");
            }

            DateTime ngayKetThuc;
            while (true)
            {
                Console.Write("║  Nhap ngay ket thuc (yyyy-MM-dd): ");
                string inputNgayKT = Console.ReadLine();

                if (!DateTime.TryParse(inputNgayKT, out ngayKetThuc))
                {
                    Console.WriteLine("║    Loi: Dinh dang ngay khong hop le. Vui long nhap lai.");
                    continue;
                }

                if (ngayKetThuc <= ngayBatDau)
                {
                    Console.WriteLine("║    Loi: Ngay ket thuc phai lon hon ngay bat dau! Vui long nhap lai.");
                    continue;
                }
                break;
            }

            Console.Write("║  Nhap ma sinh vien chu tri (SVxxx): ");
            string maSV = Console.ReadLine();
            Console.Write("║  Nhap ten sinh vien: ");
            string tenSV = Console.ReadLine();
            Console.Write("║  Nhap khoa sinh vien: ");
            string khoaSV = Console.ReadLine();

            Console.Write("║  Nhap ma giang vien huong dan (GVxxx): ");
            string maGV = Console.ReadLine();
            Console.Write("║  Nhap ten giang vien: ");
            string tenGV = Console.ReadLine();
            Console.Write("║  Nhap khoa giang vien: ");
            string khoaGV = Console.ReadLine();

            Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");
            Console.WriteLine("║  Chon linh vuc:                                                                                    ║");
            Console.WriteLine("║    [1] Ly thuyet                                                                                   ║");
            Console.WriteLine("║    [2] Kinh te                                                                                     ║");
            Console.WriteLine("║    [3] Cong nghe                                                                                   ║");
            Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");
            Console.Write("║  Lua chon cua ban: ");
            int luaChon = int.Parse(Console.ReadLine());

            DeTaiDTO deTai = null;

            switch (luaChon)
            {
                case 1:
                    Console.Write("║  De tai co ap dung thuc te khong (true/false): ");
                    bool apDung = bool.Parse(Console.ReadLine());
                    deTai = new DeTaiLyThuyetDTO { ApDungThucTe = apDung };
                    break;
                case 2:
                    Console.Write("║  Nhap so cau hoi khao sat: ");
                    int soCauHoi = int.Parse(Console.ReadLine());
                    deTai = new DeTaiKinhTeDTO { SoCauHoiKhaoSat = soCauHoi };
                    break;
                case 3:
                    Console.Write("║  Nhap moi truong (web/mobile/window): ");
                    string moiTruong = Console.ReadLine();
                    deTai = new DeTaiCongNgheDTO { MoiTruong = moiTruong };
                    break;
                default:
                    Console.WriteLine("║    Lua chon khong hop le!");
                    Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
                    return;
            }

            deTai.MaDeTai = maDeTai;
            deTai.TenDeTai = tenDeTai;
            deTai.NgayBatDau = ngayBatDau;
            deTai.NgayKetThuc = ngayKetThuc;
            deTai.SinhVienChuTri = new SinhVienDTO(maSV, tenSV, khoaSV);
            deTai.GiangVienHuongDan = new GiaoVienDTO(maGV, tenGV, khoaGV);
            deTai.HeSoTangKinhPhi = 1.0;

            danhSachDeTai.Add(deTai);
            Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");
            Console.WriteLine("║    THEM DE TAI THANH CONG!                                                                         ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
        }
        //*****************************************************************************************************************************************************************


        public void TimKiemDeTai()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                        TIM KIEM DE TAI                                             ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
            Console.Write("║  Tim theo (ma/ten/gv/sv): ");
            string loai = Console.ReadLine().Trim().ToLower();

            Console.Write("║  Nhap tu khoa tim kiem: ");
            string tuKhoa = Console.ReadLine().Trim();

            List<DeTaiDTO> ketQua = new List<DeTaiDTO>();

            switch (loai)
            {
                case "ma":
                    ketQua = deTaiBLL.TimKiemTheoMa(danhSachDeTai, tuKhoa);
                    break;
                case "ten":
                    ketQua = deTaiBLL.TimKiemTheoTen(danhSachDeTai, tuKhoa);
                    break;
                case "gv":
                    ketQua = deTaiBLL.TimKiemTheoGiangVien(danhSachDeTai, tuKhoa);
                    break;
                case "sv":
                    ketQua = deTaiBLL.TimKiemTheoSinhVien(danhSachDeTai, tuKhoa);
                    break;
                default:
                    Console.WriteLine("║    Loai tim kiem khong hop le! Chi duoc nhap: ma, ten, gv, sv                                     ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
                    return;
            }

            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║  KET QUA TIM KIEM: \"{tuKhoa}\" (Theo: {loai})");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");

            if (ketQua.Count == 0)
            {
                Console.WriteLine("║  → Khong tim thay de tai nao phu hop!                                                             ║");
            }
            else
            {
                Console.WriteLine($"║  → Tim thay {ketQua.Count} de tai phu hop:                                                                       ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
                foreach (var dt in ketQua)
                {
                    Console.WriteLine();
                    XuatThongTinDeTai(dt);
                }
                return;
            }
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
        }
        //*****************************************************************************************************************************************************************

        public void XuatDeTaiTheoGiangVien()
        {
            Console.Write("Nhap ten giang vien huong dan: ");
            string tenGV = Console.ReadLine().ToLower();

            var ketQua = danhSachDeTai.Where(dt => dt.GiangVienHuongDan.HoTen.ToLower().Contains(tenGV)).ToList();

            Console.WriteLine("+------------------------------------------------------------+");
            Console.WriteLine("|  DANH SACH DE TAI THEO GIANG VIEN HUONG DAN                |");
            Console.WriteLine("+------------------------------------------------------------+");

            if (ketQua.Count == 0)
            {
                Console.WriteLine("|  Khong co de tai nao cua giang vien nay!                   |");
            }
            else
            {
                foreach (var dt in ketQua)
                {
                    XuatTomTatDeTai(dt);
                    Console.WriteLine("--------------------------------------------------------------");
                }
            }

            Console.WriteLine("+------------------------------------------------------------+");
        }
        //*****************************************************************************************************************************************************************

        public void TangKinhPhi10PhanTramChoTatCa()
        {
            deTaiBLL.TangKinhPhi10PhanTramChoTatCa(danhSachDeTai);
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║  ✓ DA TANG KINH PHI 10% CHO TAT CA DE TAI!                                                          ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
        }
        //*****************************************************************************************************************************************************************

        public void SoSanhKinhPhiTruocVaSauTang()
        {
            double tongTruocTang = deTaiBLL.TinhTongKinhPhiTruocTang(danhSachDeTai);
            double tongSauTang = deTaiBLL.TinhTongKinhPhiSauTang(danhSachDeTai);
            double tongHoTro = deTaiBLL.TinhTongHoTroNghienCuu(danhSachDeTai);
            double tongCong = tongSauTang + tongHoTro;
            double chenhLech = tongSauTang - tongTruocTang;

            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                       SO SANH TONG KINH PHI (TRUOC VA SAU KHI TANG 10%)                            ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║  Tong kinh phi GOC (truoc tang)       : {tongTruocTang,22:N0} VND                                 ║");
            Console.WriteLine($"║  Tong kinh phi SAU TANG (110%)        : {tongSauTang,22:N0} VND                                 ║");
            Console.WriteLine($"║  Tong ho tro nghien cuu                : {tongHoTro,22:N0} VND                                ║");
            Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");
            Console.WriteLine($"║  ➤ TONG CONG (Sau tang + Ho tro)      : {tongCong,22:N0} VND                                 ║");
            Console.WriteLine($"║  ➤ Chenh lech (phan tang them)        : {chenhLech,22:N0} VND                                 ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
        }
        //*****************************************************************************************************************************************************************
        public void ThongKeDeTaiTheoTrangThai()
        {
            var thongKe = deTaiBLL.ThongKeDeTaiTheoTrangThai(danhSachDeTai);

            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                THONG KE DE TAI THEO TRANG THAI                                     ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║  [ ] Chua bat dau                      : {thongKe["CHUA BAT DAU"],5} de tai                                               ║");
            Console.WriteLine($"║  [~] Dang thuc hien                    : {thongKe["DANG THUC HIEN"],5} de tai                                               ║");
            Console.WriteLine($"║  [✓] Da hoan thanh                     : {thongKe["DA HOAN THANH"],5} de tai                                               ║");
            Console.WriteLine("╟────────────────────────────────────────────────────────────────────────────────────────────────────╢");
            Console.WriteLine($"║  TONG CONG                             : {danhSachDeTai.Count,5} de tai                                               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
        }
        //*****************************************************************************************************************************************************************

        public void XuatBangTomTat(string tieuDe, List<DeTaiDTO> danhSachKetQua)
        {
            Console.WriteLine($"\n╔════════════════════════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║  {tieuDe,-98}║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════════════════════════════════╣");

            if (danhSachKetQua.Count == 0)
            {
                Console.WriteLine("║  → Khong co de tai nao phu hop dieu kien.                                                         ║");
            }
            else
            {
                Console.WriteLine("║ [TT] MaDT  │ Ten De Tai                               │  Thoi Gian │  Tong Kinh Phi ║");
                Console.WriteLine("╠════════════╪══════════════════════════════════════════╪════════════╪════════════════╣");
                foreach (var dt in danhSachKetQua)
                {
                    XuatTomTatDeTai(dt);
                }
                Console.WriteLine("╠════════════╧══════════════════════════════════════════╧════════════╧════════════════╣");
                Console.WriteLine($"║  → Tim thay {danhSachKetQua.Count,3} de tai phu hop dieu kien.                                                            ║");
            }
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════════════════════════════════╝");
        }
        //*****************************************************************************************************************************************************************

        public void BoSung4CauCuoi()
        {
            XuatBangTomTat("DANH SACH DE TAI CO KINH PHI GOC TREN 10 TRIEU",
                deTaiBLL.LocDeTaiKinhPhiTren10Trieu(danhSachDeTai));

            XuatBangTomTat("DANH SACH DE TAI LY THUYET CO AP DUNG THUC TE",
                deTaiBLL.LocDeTaiLyThuyetApDungThucTe(danhSachDeTai));

            XuatBangTomTat("DANH SACH DE TAI KINH TE CO TREN 100 CAU HOI KHAO SAT",
                deTaiBLL.LocDeTaiKhaoSatHon100Cau(danhSachDeTai));

            XuatBangTomTat("DANH SACH DE TAI CO THOI GIAN THUC HIEN TREN 4 THANG",
                deTaiBLL.LocDeTaiThoiGianTren4Thang(danhSachDeTai));
        }
    }
}