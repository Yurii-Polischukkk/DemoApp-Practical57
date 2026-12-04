Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Введіть ваше ім'я: ");
var userName = Console.ReadLine()?.Trim();

while (string.IsNullOrWhiteSpace(userName))
{
    Console.Write("Введіть непорожнє ім'я: ");
    userName = Console.ReadLine()?.Trim();
}

Console.Write("Введіть ваш вік: ");
var input = Console.ReadLine();

while (!int.TryParse(input, out var parsedAge) || parsedAge < 0 || parsedAge > 120)
{
    Console.Write("Введіть вік числом від 0 до 120: ");
    input = Console.ReadLine();
}

var age = int.Parse(input!);
var category = age >= 18 ? "Повнолітній користувач" : "Неповнолітній користувач";

Console.WriteLine($"Вітаю {userName}!");
Console.WriteLine($"Ваш вік: {age}");
Console.WriteLine(category);
