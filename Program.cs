int [] v = new int [10];
bool ris = false;
int x;
for(int i = 0; i < v.Length; i++)
{
    Console.WriteLine("Inserisci un valore nell'array");
    v[i] = Convert.ToInt32(Console.ReadLine());
}
Console.WriteLine("Inserisci il numero che vuoi cercare");
x = Convert.ToInt32(Console.ReadLine());
int j = 0;
do
{
    if (x == v[j])
    {
        ris = true;
    }
    j++;
} while (ris != true && j < v.Length);
Console.WriteLine(ris);