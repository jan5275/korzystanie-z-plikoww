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
Pracownik Robol1 = new Pracownik
{
    Wiek = 30,
    Staz = 5,
    Zawod = "Programista",
    Pensja = 12500.50

};
Pracownik Robol2 = new Pracownik
{
    Wiek = 34,
    Staz = 4,
    Zawod = "Informatyk",
    Pensja = 125000.50

};
Pracownik Robol3 = new Pracownik
{
    Wiek = 56,
    Staz = 26,
    Zawod = "Elektryk",
    Pensja = 3000

};
List<Pracownik> robole = { Robol1, Robol2, Robol3 };
Pracownik Robol4 = new(93, 34, "Nauczyciel", 7380.67);
robole.Add(Robol4);
string json_lista = JsonSerializer.Serialize(robole);
File.WriteAllText("robole.json", json_lista);
Console.WriteLine("serializacja zakonczona");

string json_fromlista = File.ReadAllText("robole.json");
List<Pracownik> zapisani_robole = JsonSerializer.Deserialize<List<Pracownik>>(json_fromlista);
Console.WriteLine("deserializacja ukonczona");

Console.WriteLine("update");
ReadHouse("robole.json");
zapisani_robole[0].Wiek = 33;
File.WriteAllText("robole.json", JsonSerializer.Serialize(zapisani_robole));

Console.WriteLine("delete");
ReadHouse("robole.json");
zapisani_robole.RemoveAt(1);
File.WriteAllText("robole.json", JsonSerializer.Serialize(zapisani_robole));
ReadHouse("robole.json");

