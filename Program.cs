using ConsoleApp12;
using System.Text.Json;

try
{
    if (File.Exists("/jan.txt"))
    {
        File.AppendAllText("/test.txt", "12");
    }
    else
    {
        File.WriteAllText("/test.txt", "kk\n");
    }

    Console.WriteLine();
    string tekst_z_pliku = File.ReadAllText("/test.txt");
    Console.WriteLine(tekst_z_pliku);
    Console.WriteLine($"Liczba{int.Parse(tekst_z_pliku)}");
}
catch (FormatException ex)
{
    Console.WriteLine(ex.Message);
}

Pracownik Pracownik1 = new Pracownik
{
    Wiek = 30,
    Staz = 5,
    Zawod = "Programista",
    Pensja = 12500.50
};
Pracownik Pracownik2 = new Pracownik
{
    Wiek = 34,
    Staz = 4,
    Zawod = "Informatyk",
    Pensja = 125000.50
};
Pracownik Pracownik3 = new Pracownik
{
    Wiek = 56,
    Staz = 26,
    Zawod = "Elektryk",
    Pensja = 3000
};

List<Pracownik> pracownicy = [Pracownik1, Pracownik2, Pracownik3];
Pracownik Pracownik4 = new(93, 34, "Nauczyciel", 7380.67);
pracownicy.Add(Pracownik4);

string json_lista = JsonSerializer.Serialize(pracownicy);
File.WriteAllText("pracownicy.json", json_lista);
Console.WriteLine("serializacja zakonczona");

string json_fromlista = File.ReadAllText("pracownicy.json");
List<Pracownik> zapisani_pracownicy = JsonSerializer.Deserialize<List<Pracownik>>(json_fromlista)!;
Console.WriteLine("deserializacja ukonczona");

Console.WriteLine("update");
zapisani_pracownicy[0].Wiek = 33;
File.WriteAllText("pracownicy.json", JsonSerializer.Serialize(zapisani_pracownicy));

Console.WriteLine("delete");
zapisani_pracownicy.RemoveAt(1);
File.WriteAllText("pracownicy.json", JsonSerializer.Serialize(zapisani_pracownicy));
