namespace DTO_QLDeTai
{
    public class DeTaiKinhTeDTO : DeTaiDTO, IPhiHoTroNghienCuuDTO
    {
        private int soCauHoiKhaoSat;

        public int SoCauHoiKhaoSat
        {
            get { return soCauHoiKhaoSat; }
            set { soCauHoiKhaoSat = value; }
        }

        public override double TinhKinhPhi()
        {
            return soCauHoiKhaoSat > 100 ? 12000000 : 7000000;
        }

        public override double TinhHoTroNghienCuu()
        {
            return soCauHoiKhaoSat > 100 ? soCauHoiKhaoSat * 550 : soCauHoiKhaoSat * 450;
        }
    }
}