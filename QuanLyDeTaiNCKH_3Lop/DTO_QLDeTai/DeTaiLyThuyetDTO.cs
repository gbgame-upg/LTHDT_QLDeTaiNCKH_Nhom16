namespace DTO_QLDeTai
{
    public class DeTaiLyThuyetDTO : DeTaiDTO
    {
        private bool apDungThucTe;

        public bool ApDungThucTe
        {
            get { return apDungThucTe; }
            set { apDungThucTe = value; }
        }

        public override double TinhKinhPhi()
        {
            return apDungThucTe ? 15000000 : 8000000;
        }
    }
}