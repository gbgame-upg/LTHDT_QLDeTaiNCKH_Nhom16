using System;

namespace DTO_QLDeTai
{
    public abstract class DeTaiDTO
    {
        protected string maDeTai;
        protected string tenDeTai;
        protected DateTime ngayBatDau;
        protected DateTime ngayKetThuc;
        protected SinhVienDTO sinhVienChuTri;
        protected GiaoVienDTO giangVienHuongDan;
        protected double heSoTangKinhPhi;

        public string MaDeTai
        {
            get { return maDeTai; }
            set
            {
                if (KiemTraMaDeTaiHopLe(value))
                    maDeTai = value.ToUpper();
                else
                    throw new ArgumentException("Ma de tai khong hop le! Dinh dang: DTxxx (VD: DT001)");
            }
        }

        public string TenDeTai
        {
            get { return tenDeTai; }
            set { tenDeTai = value; }
        }

        public DateTime NgayBatDau
        {
            get { return ngayBatDau; }
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("Ngay bat dau khong duoc lon hon ngay hien tai!");
                ngayBatDau = value;
            }
        }

        public DateTime NgayKetThuc
        {
            get { return ngayKetThuc; }
            set
            {
                if (value <= ngayBatDau)
                    throw new ArgumentException("Ngay ket thuc phai lon hon ngay bat dau!");
                ngayKetThuc = value;
            }
        }

        public SinhVienDTO SinhVienChuTri
        {
            get { return sinhVienChuTri; }
            set { sinhVienChuTri = value; }
        }

        public GiaoVienDTO GiangVienHuongDan
        {
            get { return giangVienHuongDan; }
            set { giangVienHuongDan = value; }
        }

        public double HeSoTangKinhPhi
        {
            get { return heSoTangKinhPhi; }
            set { heSoTangKinhPhi = value; }
        }

        public DeTaiDTO()
        {
            maDeTai = "DT000";
            tenDeTai = "Chua dat ten";
            ngayBatDau = DateTime.Now;
            ngayKetThuc = DateTime.Now.AddMonths(3);
            sinhVienChuTri = new SinhVienDTO();
            giangVienHuongDan = new GiaoVienDTO();
            heSoTangKinhPhi = 1.0;
        }

        public bool KiemTraMaDeTaiHopLe(string maSo)
        {
            return maSo.Length == 5 && maSo.StartsWith("DT") && int.TryParse(maSo.Substring(2), out _);
        }

        public static string TaoMaDeTaiTuDong(int stt)
        {
            return $"DT{stt:000}";
        }

        public abstract double TinhKinhPhi();

        public double TinhKinhPhiSauTang()
        {
            return TinhKinhPhi() * heSoTangKinhPhi;
        }

        public void TangKinhPhi10PhanTram()
        {
            heSoTangKinhPhi = 1.10;
        }

        public virtual double TinhHoTroNghienCuu()
        {
            return 0;
        }

        public int SoThangThucHien()
        {
            if (ngayBatDau >= ngayKetThuc)
                return 0;

            int soThang = (ngayKetThuc.Year - ngayBatDau.Year) * 12 + ngayKetThuc.Month - ngayBatDau.Month;

            if (ngayKetThuc.Day < ngayBatDau.Day)
                soThang--;

            return Math.Max(soThang, 1);
        }

        public int SoNgayThucHien()
        {
            if (ngayBatDau >= ngayKetThuc)
                return 0;
            return (ngayKetThuc - ngayBatDau).Days;
        }

        public bool DaHoanThanh()
        {
            return DateTime.Now > ngayKetThuc;
        }

        public bool DangThucHien()
        {
            return DateTime.Now >= ngayBatDau && DateTime.Now <= ngayKetThuc;
        }

        public string TrangThaiThucHien()
        {
            if (DateTime.Now < ngayBatDau)
                return "CHUA BAT DAU";
            else if (DateTime.Now > ngayKetThuc)
                return "DA HOAN THANH";
            else
                return "DANG THUC HIEN";
        }

        public double TongKinhPhi()
        {
            return TinhKinhPhiSauTang() + TinhHoTroNghienCuu();
        }

        protected string CatChuoi(string chuoi, int doDai)
        {
            if (chuoi.Length <= doDai)
                return chuoi;
            return chuoi.Substring(0, doDai - 3) + "...";
        }
    }
}