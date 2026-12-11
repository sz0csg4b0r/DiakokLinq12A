namespace DiakokLinq12A.Model
{
    internal class Diakok
    {
        private string _nev;
        private int _eletkor;
        private string _osztaly;
        private double _atlag;

        public string Nev { get => _nev; set => _nev = value; }
        public int Eletkor { get => _eletkor; set => _eletkor = value; }
        public string Osztaly { get => _osztaly; set => _osztaly = value; }
        public double Atlag { get => _atlag; set => _atlag = value; }

        public Diakok(string nev, int eletkor, string osztaly, double atlag)
        {
            Nev = nev;
            Eletkor = eletkor;
            Osztaly = osztaly;
            Atlag = atlag;
        }

        public Diakok()
        {
        }

        public override string ToString()
        {
            return $"A diak neve: {Nev}, életkora: {Eletkor} ({Osztaly}-{Atlag})";
        }

    }
}
