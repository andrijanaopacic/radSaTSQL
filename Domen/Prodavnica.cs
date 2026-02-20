namespace Domen
{
    public class Prodavnica
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Adresa { get; set; }
        public Sediste Sediste { get; set; }

        public override string? ToString()
        {
            return $"{Id} {Naziv}, {Adresa}";
        }
    }
}
