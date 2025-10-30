namespace DTO_QLDeTai
{
    public class DeTaiCongNgheDTO : DeTaiDTO, IPhiHoTroNghienCuuDTO
    {
        private string moiTruong;

        public string MoiTruong
        {
            get { return moiTruong; }
            set { moiTruong = value; }
        }

        public override double TinhKinhPhi()
        {
            switch (moiTruong?.ToLower())
            {
                case "web":
                case "mobile":
                    return 15000000;
                case "window":
                    return 10000000;
                default:
                    return 10000000;
            }
        }

        public override double TinhHoTroNghienCuu()
        {
            switch (moiTruong?.ToLower())
            {
                case "mobile":
                    return 1000000;
                case "web":
                    return 800000;
                case "window":
                    return 500000;
                default:
                    return 0;
            }
        }
    }
}