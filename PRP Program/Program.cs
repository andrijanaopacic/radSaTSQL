using BrokerBazePodataka;
using Domen;

namespace PRP_Termin_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Proizvod proizvod = new Proizvod
            {
                Id = 4,
                Sifra = 1001,
                Naziv = "Keks",
                JedinicnaCena = 150.75,
                JedinicaMere = "kom",
                Aktivan = true,
                Vrsta = new VrstaProizvoda
                {
                    Id = 3,
                    Naziv = "Slatkisi"
                }
            };

            Prodavnica prodavnica = new Prodavnica
            {
                Id = 1,
                Naziv = "Maxi",
                Adresa = "Jove Ilica 152",
                Sediste = Sediste.NoviSad,
            };
            Sediste novoSediste = Sediste.Beograd;

            Stanje stanje = new Stanje
            {
                Proizvod = proizvod,
                Prodavnica = prodavnica,
                Datum = DateTime.Now,
                Kolicina = 250m
            };

            try
            {
                while (true)
                {
                    Console.WriteLine("\n----------------------------------------------");
                    Console.WriteLine("Izaberite opciju:");
                    Console.WriteLine("1. Ubaci proizvod");
                    Console.WriteLine("2. Ubaci proizvod i vrati ID");
                    Console.WriteLine("3. Prikazi sve vrste proizvoda");
                    Console.WriteLine("4. Izmeni sediste prodavnice");
                    Console.WriteLine("5. Dodaj stanje");
                    Console.WriteLine("6. Obrisi proizvod");
                    Console.WriteLine("7. Pronadji proizvod sa najvecim stanjem");
                    Console.WriteLine("8. Pronadji proizvod sa najvecim stanjem u odredjenoj prodavnici");
                    Console.WriteLine("9. Ispisi vrednost zaliha proizvoda u prodavnici");
                    Console.WriteLine("0. Izlaz");
                    Console.WriteLine("----------------------------------------------");
                    Console.Write("Vas izbor: ");

                    string izbor = Console.ReadLine();

                    if (izbor == "0") return;
                    switch (izbor)
                    {
                        case "1":
                            Broker.Instance.UbaciProizvod(proizvod);
                            break;
                        case "2":
                            Broker.Instance.UbaciProizvodIVratiId(proizvod);
                            break;
                        case "3":
                            Broker.Instance.PrikaziSveVrsteProizvoda();
                            break;
                        case "4":
                            Broker.Instance.IzmeniSedisteProdavnice(prodavnica, novoSediste);
                            break;
                        case "5":
                            //Broker.Instance.DodajStanje(stanje);
                            Broker.Instance.DodajStanjeProcedura(stanje);
                            break;
                        case "6":
                            Broker.Instance.ObrisiProizvod(proizvod);
                            break;
                        case "7":
                            //Proizvod p = Broker.Instance.PronadjiProizvodSaNajvecimStanjem();
                            Proizvod p = Broker.Instance.PronadjiProizvodSaNajvecimStanjemPogled();
                            Console.WriteLine(p);
                            break;
                        case "8":
                            p = Broker.Instance.PronadjiProizvodSaNajvecimStanjemUProd(prodavnica);
                            Console.WriteLine(p);
                            break;
                        case "9":
                            Broker.Instance.IspisiVrednostZaliha(proizvod, prodavnica);
                            break;
                        default:
                            Console.WriteLine("Nepoznata opcija. Pokusajte ponovo.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Doslo je do greske: " + ex.Message);
            }

        }
    }
}
