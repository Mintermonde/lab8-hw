Queue<(string secname, double value)> clients = new Queue<(string, double)>();

Random rand = new Random();
int n = rand.Next(3, 16); // заполняем очередь случайными клиентами йоу
string[] secname = { "Сачек", "Липский", "Кальсин", "Лавров", "Поляков", "Саржинский", "Дубинин", "Голубчиков", "Никитин" };

for (int i = 0; i < n; i++)
{
    string onesecname = secname[rand.Next(secname.Length)];
    double value = rand.Next(1000, 50001) + rand.NextDouble() * 1000;
    clients.Enqueue((onesecname, value));
}

Console.WriteLine("Очередь клиентов банка:");
foreach (var client in clients)
{
    Console.WriteLine($"{client.secname}: {client.value:F2} грн");
}
Console.WriteLine();

int richCount = 0;
Queue<(string onesecname, double value)> tempQueue = new Queue<(string, double)>(clients);
while (tempQueue.Count > 0)
{
    var client = tempQueue.Dequeue();
    if (client.value > 10000) richCount++;
}

Console.WriteLine($"Количество клиентов с суммой > 10000 грн: {richCount}");
Console.WriteLine($"Всего клиентов: {n}");