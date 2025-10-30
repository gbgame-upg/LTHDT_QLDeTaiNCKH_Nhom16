using System;

namespace DTO_QLDeTai
{
    public class GiaoVienDTO
    {
        private string maSo;
        private string hoTen;
        private string khoa;

        public string MaSo
        {
            get { return maSo; }
            set
            {
                if (KiemTraMaGiaoVienHopLe(value))
                    maSo = value.ToUpper();
                else
                    throw new ArgumentException("Ma giao vien khong hop le! Dinh dang: GVxxx (VD: GV001)");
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

        public GiaoVienDTO()
        {
            maSo = "GV000";
            hoTen = "Chua cap nhat";
            khoa = "Chua cap nhat";
        }

        public GiaoVienDTO(string ma, string ten, string khoa)
        {
            this.MaSo = ma;
            this.hoTen = ten;
            this.khoa = khoa;
        }

        public bool KiemTraMaGiaoVienHopLe(string maSo)
        {
            return maSo.Length == 5 && maSo.StartsWith("GV") && int.TryParse(maSo.Substring(2), out _);
        }
    }
}