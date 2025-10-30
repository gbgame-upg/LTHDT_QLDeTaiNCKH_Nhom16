using System;

namespace DTO_QLDeTai
{
    public class SinhVienDTO
    {
        private string maSo;
        private string hoTen;
        private string khoa;

        public string MaSo
        {
            get { return maSo; }
            set
            {
                if (KiemTraMaSinhVienHopLe(value))
                    maSo = value.ToUpper();
                else
                    throw new ArgumentException("Ma sinh vien khong hop le! Dinh dang: SVxxx (VD: SV001)");
            }
        }

        public string HoTen
        {
            get { return hoTen; }
            set { hoTen = value; }
        }

        public string Khoa
        {
            get { return khoa; }
            set { khoa = value; }
        }

        public SinhVienDTO()
        {
            maSo = "SV000";
            hoTen = "Chua cap nhat";
            khoa = "Chua cap nhat";
        }

        public SinhVienDTO(string ma, string ten, string khoa)
        {
            this.MaSo = ma;
            this.hoTen = ten;
            this.khoa = khoa;
        }

        private bool KiemTraMaSinhVienHopLe(string maSo)
        {
            return !string.IsNullOrWhiteSpace(maSo)
                   && maSo.Length == 5
                   && maSo.ToUpper().StartsWith("SV")
                   && int.TryParse(maSo.Substring(2), out _);
        }
    }
}