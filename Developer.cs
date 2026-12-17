namespace Responsi
{
    public abstract class Developer
    {
        private string nama;
        public string Nama
        {
            get { return nama; }
            set
            {
                if (value == "") throw new Exception("Nama wajib diisi");
                nama = value;
            }
        }
        public int Fitur { get; set; }
        public int Bug { get; set; }

        public abstract int HitungGaji();
    }

    public class Fulltime : Developer
    {
        public override int HitungGaji()
        {
            return 5000000 + Fitur * 20000 - Bug * 5000;
        }
    }

    public class Freelance : Developer
    {
        public override int HitungGaji()
        {
            return Fitur * 400000 - Bug * 50000;
        }
    }
}
