
Console.WriteLine("Was für einen Artikel kaufst du?");
Console.ReadLine();

Console.WriteLine("Wie gross ist der Preis?");
string price = Console.ReadLine();
double priceNumber = double.Parse(price);

int amountNumber;

do
{
    Console.WriteLine("Wie viele Artikel kaufst du?");
    string amount = Console.ReadLine();
    amountNumber = int.Parse(amount);
}
while (amountNumber <= 0);

Console.WriteLine("Wie gross ist der Rabatt? (kann auch 0 sein)");
string Rabatt = Console.ReadLine();
double RabattNumber = double.Parse(Rabatt);

double preis = amountNumber * priceNumber;

Console.WriteLine("Der Preis ist " + preis);

for (int i = 0; i < amountNumber; i++)
{
    Console.WriteLine("Etikett " + (i + 1));
}

if (RabattNumber > 0)
{
    double totalRabatt = preis / 100 * RabattNumber;
    double newPrice = preis - totalRabatt;
    Console.WriteLine("Der neue Preis ist " + newPrice);
}
else
{
    Console.WriteLine("Dieser Artikel hat keinen Rabatt");
}