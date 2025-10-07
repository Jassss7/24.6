// See https://aka.ms/new-console-template for more information
//chiedere utente qnt amici,array di amici della dimensione richiesta,chiedere num e cogn di all e met array e stam tutto
using _24._6;

Console.WriteLine("inserisci numero degli amici");
int n;
while (!int.TryParse(Console.ReadLine(), out n))
{
    Console.WriteLine("Errore");
}

Amico[] Amici = new Amico[n];
for(int i = 0; i < Amici.Length; i++)
{
    Amici[i] = new Amico();
    Console.WriteLine("inserisci nome");
    Amici[i].Nome = Console.ReadLine();
    Console.WriteLine("inserisci cognome");
    Amici[i].Cognome = Console.ReadLine();

}
foreach(Amico amico in Amici)
{
    Console.WriteLine(amico.ToString());
}