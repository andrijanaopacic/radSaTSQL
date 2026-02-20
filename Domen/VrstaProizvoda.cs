namespace Domen
{
    public class VrstaProizvoda
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public override string? ToString()
        {
            return $"{Id} - {Naziv}";
        }
    }
}
