using patterns_infsec.Domain;
using patterns_infsec.Patterns;

Console.OutputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Console.Clear();
    Console.WriteLine("Паттерны проектирования в задачах ИБ");
    Console.WriteLine("====================================");
    Console.WriteLine("1. Factory Method - создание пользователей с разными уровнями доступа");
    Console.WriteLine("2. Proxy - контроль доступа к защищенным данным");
    Console.WriteLine("3. Chain of Responsibility - последовательная проверка входа");
    Console.WriteLine("4. Управление пользователями");
    Console.WriteLine("0. Выход");
    Console.WriteLine();
    Console.Write("Выберите паттерн: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            FactoryMethod.Run();
            break;
        case "2":
            ProxyPattern.Run();
            break;
        case "3":
            ChainOfResponsibility.Run();
            break;
        case "4":
            UserManagement.Run();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Неизвестный пункт меню.");
            WaitForEnter();
            break;
    }
}

static void WaitForEnter()
{
    Console.WriteLine();
    Console.Write("Нажмите Enter, чтобы продолжить...");
    Console.ReadLine();
}
