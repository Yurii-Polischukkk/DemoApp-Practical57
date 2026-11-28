Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Введіть ваше ім'я: ");
var userName = Console.ReadLine()?.Trim();

while (string.IsNullOrWhiteSpace(userName))
{
    Console.Write("Введіть непорожнє ім'я: ");
    userName = Console.ReadLine()?.Trim();
}

Console.WriteLine($"Вітаю {userName}!");
