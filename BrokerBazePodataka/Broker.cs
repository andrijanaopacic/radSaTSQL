using System.Data;
using System.Diagnostics;
using Domen;
using Microsoft.Data.SqlClient;

namespace BrokerBazePodataka
{
    public class Broker
    {
        DbConnection connection;

        // singleton
        private static Broker instance;

        private Broker()
        {
            connection = new DbConnection();
        }

        public static Broker Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Broker();
                }
                return instance;
            }
        }

        public void UbaciProizvod(Proizvod p)
        {
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();
                SqlCommand command = connection.CreateCommand();
                command.CommandText = $"insert into PROIZVOD (SIFRA, NAZIV, JEDINICNA_CENA, JEDINICA_MERE, AKTIVAN, VRSTA) values ({p.Sifra},'{p.Naziv}',{p.JedinicnaCena},'{p.JedinicaMere}','{p.Aktivan}',{p.Vrsta.Id})";
                //Console.WriteLine(command.CommandText);
                //insert into PROIZVOD (SIFRA, NAZIV, JEDINICNA_CENA, JEDINICA_MERE, AKTIVAN, VRSTA) values (1001,'Keks',150,75,'kom','True',4) 
                //испише цену као 150,75 и онда то гледа као два параметра уместо једног - лако се погреши
                //command.CommandText = $"insert into PROIZVOD (SIFRA, NAZIV, JEDINICNA_CENA, JEDINICA_MERE, AKTIVAN, VRSTA) values (1001,'Keks',150.75,'kom','True',4)";
                //запис изнад је исправан, али опет је могуће да се поткраде нека грешка ако се упити шаљу на овај начин
                //РЕШЕЊЕ -> користити параметризоване упите

                command.CommandText = "insert into PROIZVOD values (@sifra, @naziv, @jedinicnaCena, @jedinicaMere, @aktivan, @vrsta)";

                command.Parameters.Clear();
                command.Parameters.AddWithValue("@sifra", p.Sifra);
                command.Parameters.AddWithValue("@naziv", p.Naziv);
                command.Parameters.AddWithValue("@jedinicnaCena", p.JedinicnaCena);
                command.Parameters.AddWithValue("@jedinicaMere", p.JedinicaMere);
                command.Parameters.AddWithValue("@aktivan", p.Aktivan);
                command.Parameters.AddWithValue("@vrsta", p.Vrsta.Id);

                int brojSacuvanihRedova = command.ExecuteNonQuery();
                if (brojSacuvanihRedova == 1)
                {
                    Console.WriteLine("Uspesno sacuvan proizvod u bazu podataka.");
                    connection.Commit();
                }
                else
                {
                    Console.WriteLine("Doslo je do greske prilikom cuvanja proizvoda u bazu podataka.");
                }
            }
            catch (Exception ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>>" + ex.Message);
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public void UbaciProizvodIVratiId(Proizvod p)
        {
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();
                SqlCommand command = connection.CreateCommand();
                command.CommandText = "insert into PROIZVOD output inserted.Id values (@sifra, @naziv, @jedinicnaCena, @jedinicaMere, @aktivan, @vrsta)";
                command.Parameters.Clear();

                command.Parameters.AddWithValue("@sifra", p.Sifra);
                command.Parameters.AddWithValue("@naziv", p.Naziv);
                command.Parameters.AddWithValue("@jedinicnaCena", p.JedinicnaCena);
                command.Parameters.AddWithValue("@jedinicaMere", p.JedinicaMere);
                command.Parameters.AddWithValue("@aktivan", p.Aktivan);
                command.Parameters.AddWithValue("@vrsta", p.Vrsta.Id);

                int noviId = (int)command.ExecuteScalar();
                Console.WriteLine($"Uspesno sacuvan proizvod - id: {noviId}");
                p.Id = noviId;
                connection.Commit();
            }
            catch (Exception ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>>" + ex.Message);
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public void PrikaziSveVrsteProizvoda()
        {
            try
            {
                connection.OpenConnection();
                SqlCommand command = connection.CreateCommand();
                command.CommandText = "select * from VRSTA_PROIZVODA";
                using SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    //int id = reader.GetInt32(0);
                    //int id = (int)reader[0];
                    int id = (int)reader["id"];
                    //string naziv = reader.GetString(1);
                    string naziv = (string)reader["naziv"];

                    VrstaProizvoda vrsta = new VrstaProizvoda();
                    vrsta.Id = id;
                    vrsta.Naziv = naziv;

                    Console.WriteLine(vrsta);
                }
                //reader.Close(); //можемо да убацимо using код декларације reader-а па не морамо ручно да затварамо
            }
            catch (Exception ex)
            {
                Debug.WriteLine(">>>" + ex.Message);
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public void IzmeniSedisteProdavnice(Prodavnica prodavnica, Sediste novoSediste)
        {
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();
                SqlCommand command = connection.CreateCommand();
                command.CommandText = "update PRODAVNICA set SEDISTE = @novoSediste where ID = @idProdavnice";
                command.Parameters.Clear();

                //command.Parameters.AddWithValue("@novoSediste", "Uzice");
                command.Parameters.AddWithValue("@novoSediste", novoSediste.ToString());
                command.Parameters.AddWithValue("@idProdavnice", prodavnica.Id);

                int brojIzmenjenihRedova = command.ExecuteNonQuery();
                if (brojIzmenjenihRedova == 1)
                {
                    Console.WriteLine("Uspesno izmenjeno sediste prodavnice.");
                    connection.Commit();
                }
                else
                {
                    Console.WriteLine("Doslo je do greske prilikom izmene sedista prodavnice.");
                }
            }
            catch (Exception ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>>" + ex.Message);
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public void DodajStanjeProcedura(Stanje stanje)
        {
            connection.OpenConnection();
            connection.BeginTransaction();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "sp_DodajStanje";

            command.Parameters.Clear();
            command.Parameters.AddWithValue("@ProizvodId", stanje.Proizvod.Id);
            command.Parameters.AddWithValue("@ProdavnicaId", stanje.Prodavnica.Id);
            command.Parameters.AddWithValue("@Datum", stanje.Datum);
            command.Parameters.AddWithValue("@Kolicina", stanje.Kolicina);

            try
            {
                int brojSacuvanihRedova = command.ExecuteNonQuery();
                if (brojSacuvanihRedova == 1)
                {
                    Console.WriteLine("Uspesno sacuvano stanje u bazu podataka.");
                    connection.Commit();
                }
                else
                {
                    Console.WriteLine("Stanje nije sacuvano u bazu podataka.");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Doslo je do greske prilikom izvrsavanja procedure: {ex.Number} - {ex.Message}");
                connection.Rollback();
            }
            finally
            {
                command.CommandType = CommandType.Text; // враћамо тип команде на Text након извршавања процедуре
                command.Parameters.Clear();
                connection.CloseConnection();
            }
        }

        public void ObrisiProizvod(Proizvod p)
        {
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();
                SqlCommand command = connection.CreateCommand();
                command.CommandText = "delete from PROIZVOD where ID = @id";
                command.Parameters.AddWithValue("@id", p.Id);
                int brojObrisanihRedova = command.ExecuteNonQuery();
                if (brojObrisanihRedova == 1)
                {
                    Console.WriteLine("Uspesno obrisan proizvod iz baze podataka.");
                    connection.Commit();
                }
                else
                {
                    Console.WriteLine("Doslo je do greske prilikom brisanja proizvoda iz baze podataka.");
                }
            }
            catch (Exception ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>>" + ex.Message);
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public Proizvod PronadjiProizvodSaNajvecimStanjem()
        {
            Proizvod p = new Proizvod();
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();
                SqlCommand command = connection.CreateCommand();
                decimal stanje = 0m;
                command.CommandText = "select * from PROIZVOD P join VRSTA_PROIZVODA V on (P.Vrsta=V.Id) join" +
                    " STANJE S on (P.Id=S.ProizvodId) where " +
                    "S.KOLICINA=(select max(KOLICINA) from STANJE);";
                using SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    p.Id = (int)reader[0];
                    p.Sifra = (int)reader[1];
                    p.Naziv = (string)reader[2];
                    p.JedinicnaCena = (double)reader[3];
                    p.JedinicaMere = (string)reader["jedinica_mere"];
                    p.Aktivan = (bool)reader["aktivan"];
                    p.Vrsta = new VrstaProizvoda
                    {
                        Id = (int)reader["vrsta"],
                        Naziv = (string)reader[8]
                    };
                    stanje = (decimal)reader["kolicina"];
                }
                Console.WriteLine($"Najveca kolicina: {stanje}");
                return p;
            }
            catch (Exception ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>>" + ex.Message);
                return null;
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public Proizvod PronadjiProizvodSaNajvecimStanjemPogled()
        {
            Proizvod p = new Proizvod();
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();
                SqlCommand command = connection.CreateCommand();
                decimal stanje = 0m;
                // на овај начин користимо поглед уместо да радимо join-ове, што је читљивије и боље ако често користимо исте податке
                command.CommandText = $"select * from STANJA_PROIZVODA where " +
                    "KOLICINA=(select max(KOLICINA) from STANJA_PROIZVODA);";
                using SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    p.Naziv = (string)reader[4];
                    p.Vrsta = new VrstaProizvoda
                    {
                        Naziv = (string)reader["naziv_vrste"]
                    };
                    p.Id = (int)reader[0];
                    p.JedinicnaCena = (double)reader["jedinicna_cena"];
                    stanje = (decimal)reader["kolicina"];
                }
                // пошто смо приликом креирања погледа укључили само одређне колоне, неке информације нису доступне
                Console.WriteLine($"Najveca kolicina: {stanje}");
                return p;
            }
            catch (Exception ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>>" + ex.Message);
                return null;
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public void IspisiVrednostZaliha(Proizvod proizvod, Prodavnica prodavnica)
        {
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();
                SqlCommand command = connection.CreateCommand();
                command.CommandText = "select dbo.vrednost(@ProizvodId,@ProdavnicaId);"; // ако изоставимо dbo. добијамо грешку да не може да пронађе функцију
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@ProizvodId", proizvod.Id);
                command.Parameters.AddWithValue("@ProdavnicaId", prodavnica.Id);
                decimal vrednostZaliha = (decimal)command.ExecuteScalar(); // резултат је једна вредност, па користимо ExecuteScalar()
                Console.WriteLine($"Vrednost zaliha proizvoda {proizvod.Naziv} u prodavnici {prodavnica.Naziv} je: {vrednostZaliha}");
            }
            catch (Exception ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>>" + ex.Message);
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public void DodajStanje(Stanje s)
        {
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();
                SqlCommand command = connection.CreateCommand();
                command.CommandText = "insert into STANJE values (@proizvod, @prodavnica, @datum, @kolicina)";
                command.Parameters.Clear();

                command.Parameters.AddWithValue("@proizvod", s.Proizvod.Id);
                command.Parameters.AddWithValue("@prodavnica", s.Prodavnica.Id);
                command.Parameters.AddWithValue("@datum", s.Datum);
                command.Parameters.AddWithValue("@kolicina", s.Kolicina);
                int brojSacuvanihRedova = command.ExecuteNonQuery();
                if (brojSacuvanihRedova == 1)
                {
                    Console.WriteLine("Uspesno sacuvano stanje u bazu podataka.");
                    connection.Commit();
                }
                else
                {
                    Console.WriteLine("Doslo je do greske prilikom cuvanja stanja u bazu podataka.");
                }
            }
            catch (Exception ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>>" + ex.Message);
            }
            finally
            {
                connection.CloseConnection();
            }
        }

        public Proizvod PronadjiProizvodSaNajvecimStanjemUProd(Prodavnica prodavnica)
        {
            Proizvod p = new Proizvod();
            try
            {
                connection.OpenConnection();
                connection.BeginTransaction();
                SqlCommand command = connection.CreateCommand();
                decimal stanje = 0m;
                command.CommandText = "select * from PROIZVOD P join VRSTA_PROIZVODA V on (P.Vrsta=V.Id) join" +
                    " STANJE S on (P.Id=S.ProizvodId) where " +
                    $"S.KOLICINA=(select max(KOLICINA) from STANJE where S.ProdavnicaId={prodavnica.Id});";
                using SqlDataReader reader = command.ExecuteReader();

                if (!reader.HasRows)
                {
                    Console.WriteLine($"Nema proizvoda u prodavnici {prodavnica}, ili prodavnica ne postoji u bazi.");
                    return null;
                }
                while (reader.Read())
                {
                    p.Id = (int)reader[0];
                    p.Sifra = (int)reader[1];
                    p.Naziv = (string)reader[2];
                    p.JedinicnaCena = (double)reader[3];
                    p.JedinicaMere = (string)reader["jedinica_mere"];
                    p.Aktivan = (bool)reader["aktivan"];
                    p.Vrsta = new VrstaProizvoda
                    {
                        Id = (int)reader["vrsta"],
                        Naziv = (string)reader[8]
                    };
                    stanje = (decimal)reader["kolicina"];
                }

                Console.WriteLine($"U prodavnici {prodavnica}, najveca kolicina je: {stanje}");
                return p;
            }
            catch (Exception ex)
            {
                connection.Rollback();
                Debug.WriteLine(">>>" + ex.Message);
                return null;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
    }
}
