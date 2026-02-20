namespace Domen
{
    public class Proizvod
    {
        public int Id { get; set; }
        public int Sifra { get; set; }
        public string Naziv { get; set; }
        public double JedinicnaCena { get; set; }
        public string JedinicaMere { get; set; }
        public bool Aktivan { get; set; }
        public VrstaProizvoda Vrsta { get; set; }

        public override string? ToString()
        {
            return $"{Sifra} {Naziv} - {Vrsta.Naziv}";
        }
    }
}
