// Jméno a příjmení: Jakub Sedláček
// Třída: 3.C
// Název předmětu: Programování a vývoj aplikací
// Název programu: Osobní správa kalorií (Kalorické tabulky)

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace KalorickaKalkulacka
{
    /// <summary>
    /// Reprezentuje záznam o snědeném jídle.
    /// </summary>
    public class Jidlo
    {
        public string Nazev { get; set; }
        public double Kalorie { get; set; }
    }

    /// <summary>
    /// Reprezentuje uzavřený denní přehled v historii.
    /// </summary>
    public class HistorickyDen
    {
        public double CelkemKalorii { get; set; }
        public List<Jidlo> SnedenaJidla { get; set; } = new List<Jidlo>();
    }

    /// <summary>
    /// Reprezentuje profil jednoho uživatele a jeho denní kalorický pokrok.
    /// </summary>
    public class Uzivatel
    {
        public string Jmeno { get; set; }
        public int Vek { get; set; }
        public double Vaha { get; set; }
        public double Vyska { get; set; }
        public string Pohlavi { get; set; }
        public string Cil { get; set; }
        public double KalorickyCil { get; set; }
        public double DnesVycerpano { get; set; }
        public List<Jidlo> DnesniJidla { get; set; } = new List<Jidlo>();
        public Dictionary<string, HistorickyDen> HistorieDni { get; set; } = new Dictionary<string, HistorickyDen>();
    }

    /// <summary>
    /// Hlavní třída programu zajišťující správu uživatelů, výpočty a uživatelské rozhraní.
    /// </summary>
    class Program
    {
        private static readonly string SouborDat = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data.json");
        private static Dictionary<string, Uzivatel> _databazeUzivatelu = new Dictionary<string, Uzivatel>();
        private static Uzivatel _aktualniUzivatel = null;

        /// <summary>
        /// Vstupní bod aplikace. Načte data a spustí hlavní menu.
        /// </summary>
        /// <param name="args">Argumenty příkazové řádky.</param>
        static void Main(string[] args)
        {
            NactiData();
            bool bezi = true;
            while (bezi)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===================================");
                Console.WriteLine("===   OSOBNÍ SPRÁVA KALORIÍ     ===");
                Console.WriteLine("===================================");
                Console.ResetColor();
                if (_aktualniUzivatel == null)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(" 1. "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Přihlásit se / Přepnout uživatele");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(" 2. "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Vytvořit nový profil");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(" 3. "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Ukončit program");
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("Vyberte možnost: ");
                    Console.ResetColor();
                    string volba = Console.ReadLine();
                    switch (volba)
                    {
                        case "1": PrihlasitUzivatele(); break;
                        case "2": VytvoritProfil(); break;
                        case "3": bezi = false; break;
                        default: VypisChybu("Neplatná volba."); break;
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("Přihlášený uživatel: ");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine(_aktualniUzivatel.Jmeno);
                    if (_aktualniUzivatel.DnesVycerpano > _aktualniUzivatel.KalorickyCil)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"POZOR: Překročen cíl! Dnes vyčerpáno: {_aktualniUzivatel.DnesVycerpano} / Cíl: {_aktualniUzivatel.KalorickyCil} kcal");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Dnes vyčerpáno: {_aktualniUzivatel.DnesVycerpano} / Cíl: {_aktualniUzivatel.KalorickyCil} kcal");
                    }
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\nSnědená jídla dnes:");
                    Console.ResetColor();
                    if (_aktualniUzivatel.DnesniJidla.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine(" - Zatím žádná jídla");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Gray;
                        foreach (var jidlo in _aktualniUzivatel.DnesniJidla)
                        {
                            Console.WriteLine($" - {jidlo.Nazev} ({jidlo.Kalorie} kcal)");
                        }
                    }
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("-----------------------------------");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(" 1. "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Zapsat snědené jídlo");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(" 2. "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Vynulovat denní příjem (nový den)");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(" 3. "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Odhlásit se");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(" 4. "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Ukončit program");
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("Vyberte možnost: ");
                    Console.ResetColor();
                    string volba = Console.ReadLine();
                    switch (volba)
                    {
                        case "1": ZapsatJidlo(); break;
                        case "2": VynulovatDen(); break;
                        case "3": _aktualniUzivatel = null; break;
                        case "4": bezi = false; break;
                        default: VypisChybu("Neplatná volba."); break;
                    }
                }
            }
            UlozData();
        }

        /// <summary>
        /// Umožní přihlášení existujícího uživatele ze systému.
        /// </summary>
        static void PrihlasitUzivatele()
        {
            Console.Clear();
            if (_databazeUzivatelu.Count == 0)
            {
                VypisChybu("V databázi nejsou žádní uživatelé. Vytvořte prosím nový profil.");
                return;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Seznam registrovaných uživatelů:");
            Console.ResetColor();
            foreach (var jmeno in _databazeUzivatelu.Keys)
            {
                Console.WriteLine($" - {jmeno}");
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nZadejte jméno pro přihlášení: ");
            Console.ResetColor();
            string jmenoVstup = Console.ReadLine();
            if (_databazeUzivatelu.ContainsKey(jmenoVstup))
            {
                _aktualniUzivatel = _databazeUzivatelu[jmenoVstup];
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Uživatel {jmenoVstup} úspěšně přihlášen. Pokračujte stisknutím klávesy...");
                Console.ResetColor();
                Console.ReadKey();
            }
            else
            {
                VypisChybu("Uživatel s tímto jménem neexistuje.");
            }
        }

        /// <summary>
        /// Průvodce vytvořením nového uživatelského profilu včetně validace vstupů.
        /// </summary>
        static void VytvoritProfil()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== VYTVOŘENÍ NOVÉHO PROFILU ===");
            Console.Write("Zadejte své jméno: ");
            Console.ResetColor();
            string jmeno = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(jmeno) || _databazeUzivatelu.ContainsKey(jmeno))
            {
                VypisChybu("Neplatné jméno nebo uživatel již existuje!");
                return;
            }
            int vek = NactiCisloInt("Zadejte věk: ", 1, 120);
            double vaha = NactiCisloDouble("Zadejte váhu (kg): ", 10, 300);
            double vyska = NactiCisloDouble("Zadejte výšku (cm): ", 50, 250);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Zadejte pohlaví (M/Z): ");
            Console.ResetColor();
            string pohlavi = Console.ReadLine().Trim().ToUpper();
            while (pohlavi != "M" && pohlavi != "Z")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Neplatné zadání. Zadejte M nebo Z: ");
                Console.ResetColor();
                pohlavi = Console.ReadLine().Trim().ToUpper();
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Zvolte úroveň vaší denní aktivity (výdej):");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(" 1 - "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Sedavý životní styl (+500 kcal)");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(" 2 - "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Normální životní styl (+1000 kcal)");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(" 3 - "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Aktivní životní styl (+1500 kcal)");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Vaše volba: ");
            Console.ResetColor();
            string volbaAktivity = Console.ReadLine();
            double kalorieAktivity = 1000;
            if (volbaAktivity == "1") kalorieAktivity = 500;
            else if (volbaAktivity == "3") kalorieAktivity = 1500;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Zvolte svůj cíl:");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(" 1 - "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Hubnutí");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(" 2 - "); Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("Nabírání");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Vaše volba: ");
            Console.ResetColor();
            string volbaCile = Console.ReadLine();
            string cil = (volbaCile == "1") ? "hubnuti" : "nabirani";
            double bmr = (pohlavi == "M")
                ? (10 * vaha) + (6.25 * vyska) - (5 * vek) + 5
                : (10 * vaha) + (6.25 * vyska) - (5 * vek) - 161;
            double celkovyMetabolismus = bmr + kalorieAktivity;
            double kalorickyCil = (cil == "hubnuti") ? celkovyMetabolismus - 500 : celkovyMetabolismus + 300;
            Uzivatel novyUzivatel = new Uzivatel
            {
                Jmeno = jmeno,
                Vek = vek,
                Vaha = vaha,
                Vyska = vyska,
                Pohlavi = pohlavi,
                Cil = cil,
                KalorickyCil = Math.Round(kalorickyCil),
                DnesVycerpano = 0,
                DnesniJidla = new List<Jidlo>(),
                HistorieDni = new Dictionary<string, HistorickyDen>()
            };
            _databazeUzivatelu.Add(jmeno, novyUzivatel);
            _aktualniUzivatel = novyUzivatel;
            UlozData();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nProfil úspěšně vytvořen! Váš denní cíl je {_aktualniUzivatel.KalorickyCil} kcal.");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Pokračujte stisknutím klávesy...");
            Console.ResetColor();
            Console.ReadKey();
        }

        /// <summary>
        /// Přičte zadané kalorie k aktuálnímu dennímu stavu přihlášeného uživatele.
        /// </summary>
        static void ZapsatJidlo()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== ZÁPIS JÍDLA ===");
            Console.Write("Zadejte název jídla: ");
            Console.ResetColor();
            string nazev = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nazev))
            {
                VypisChybu("Název jídla nesmí být prázdný.");
                return;
            }
            double kalorie = NactiCisloDouble("Zadejte kalorickou hodnotu (kcal): ", 1, 5000);
            _aktualniUzivatel.DnesVycerpano += kalorie;
            _aktualniUzivatel.DnesniJidla.Add(new Jidlo { Nazev = nazev, Kalorie = kalorie });
            UlozData();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Jídlo '{nazev}' ({kalorie} kcal) bylo zapsáno.");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Pokračujte stisknutím klávesy...");
            Console.ResetColor();
            Console.ReadKey();
        }

        /// <summary>
        /// Vynuluje denní vyčerpané kalorie pro aktuálního uživatele.
        /// </summary>
        static void VynulovatDen()
        {
            string dnesniDatum = DateTime.Now.ToString("dd.MM.yyyy");
            HistorickyDen zaznamDne = new HistorickyDen
            {
                CelkemKalorii = _aktualniUzivatel.DnesVycerpano,
                SnedenaJidla = new List<Jidlo>(_aktualniUzivatel.DnesniJidla)
            };
            if (_aktualniUzivatel.HistorieDni.ContainsKey(dnesniDatum))
            {
                _aktualniUzivatel.HistorieDni[dnesniDatum].CelkemKalorii += zaznamDne.CelkemKalorii;
                _aktualniUzivatel.HistorieDni[dnesniDatum].SnedenaJidla.AddRange(zaznamDne.SnedenaJidla);
            }
            else
            {
                _aktualniUzivatel.HistorieDni.Add(dnesniDatum, zaznamDne);
            }
            _aktualniUzivatel.DnesVycerpano = 0;
            _aktualniUzivatel.DnesniJidla.Clear();
            UlozData();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Denní příjem byl uložen do historie pod datem {dnesniDatum} a vynulován.");
            Console.ResetColor();
            Console.ReadKey();
        }

        /// <summary>
        /// Robustní načtení celého čísla z konzole s validací rozsahu.
        /// </summary>
        private static int NactiCisloInt(string vyzva, int min, int max)
        {
            int cislo;
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(vyzva);
                Console.ResetColor();
                if (int.TryParse(Console.ReadLine(), out cislo) && cislo >= min && cislo <= max)
                {
                    return cislo;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Chyba: Zadejte platné celé číslo v rozmezí {min} až {max}.");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Robustní načtení desetinného čísla z konzole s validací rozsahu.
        /// </summary>
        private static double NactiCisloDouble(string vyzva, double min, double max)
        {
            double cislo;
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(vyzva);
                Console.ResetColor();
                if (double.TryParse(Console.ReadLine(), out cislo) && cislo >= min && cislo <= max)
                {
                    return cislo;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Chyba: Zadejte platné číslo v rozmezí {min} až {max}.");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Pomocná metoda pro výpis chybových hlášení.
        /// </summary>
        private static void VypisChybu(string zprava)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Chyba: {zprava}");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Stiskněte libovolnou klávesu...");
            Console.ResetColor();
            Console.ReadKey();
        }

        /// <summary>
        /// Uloží celou databázi uživatelů do souboru JSON v adresáři aplikace.
        /// </summary>
        private static void UlozData()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(_databazeUzivatelu, options);
                File.WriteAllText(SouborDat, jsonString);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Chyba při ukládání dat: {ex.Message}");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Načte databázi uživatelů ze souboru JSON z adresáři aplikace, pokud existuje.
        /// </summary>
        private static void NactiData()
        {
            try
            {
                if (File.Exists(SouborDat))
                {
                    string jsonString = File.ReadAllText(SouborDat);
                    _databazeUzivatelu = JsonSerializer.Deserialize<Dictionary<string, Uzivatel>>(jsonString)
                                         ?? new Dictionary<string, Uzivatel>();
                }
                else
                {
                    _databazeUzivatelu = new Dictionary<string, Uzivatel>();
                }
            }
            catch (Exception)
            {
                _databazeUzivatelu = new Dictionary<string, Uzivatel>();
            }
        }
    }
}