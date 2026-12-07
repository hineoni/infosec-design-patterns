using patterns_infsec.Domain;

namespace patterns_infsec.Patterns;

public static class ProxyPattern
{
    private static readonly List<ProtectedDocument> Documents =
    [
        new("DOC-001", "Общая памятка по безопасности", "Базовые правила работы с корпоративными системами.", SecurityClearance.Open),
        new("DOC-002", "Инструкция для сотрудников", "Порядок подачи заявок на доступ.", SecurityClearance.InternalUse),
        new("DOC-003", "Отчет по проверке безопасности", "Результаты внутренней проверки системы.", SecurityClearance.Secret),
        new("DOC-004", "Схема серверной инфраструктуры", "Описание серверов и сетевых сегментов.", SecurityClearance.TopSecret),
        new("DOC-005", "План действий при инциденте", "Порядок действий при критическом инциденте.", SecurityClearance.SpecialImportance)
    ];

    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Proxy: мандатный контроль доступа к документам");
            Console.WriteLine("==============================================");
            Console.WriteLine("1. Попробовать открыть документ");
            Console.WriteLine("2. Показать пользователей");
            Console.WriteLine("3. Показать защищенные документы");
            Console.WriteLine("4. Изменить гриф документа");
            Console.WriteLine("0. Назад");
            Console.WriteLine();
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    TryOpenDocument();
                    break;
                case "2":
                    ShowUsers();
                    break;
                case "3":
                    ShowDocuments();
                    break;
                case "4":
                    ChangeDocumentClearance();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }

            WaitForEnter();
        }
    }

    private static void TryOpenDocument()
    {
        var user = ConsoleSelectors.SelectUser();
        if (user is null)
        {
            return;
        }

        var document = SelectDocument();
        if (document is null)
        {
            return;
        }

        IDataStorage storage = new SecureDataStorage(Documents);
        IDataStorage proxy = new AccessControlProxy(storage, user, Documents);

        Console.WriteLine();
        Console.WriteLine($"Пользователь {user.Login} пытается открыть документ {document.Code}.");
        Console.WriteLine(proxy.ReadDocument(document.Code));
    }

    private static ProtectedDocument? SelectDocument()
    {
        ShowDocuments();
        Console.Write("Введите номер документа: ");
        return ReadByNumber(Documents);
    }

    private static void ChangeDocumentClearance()
    {
        var document = SelectDocument();
        if (document is null)
        {
            return;
        }

        var clearance = SelectClearance();
        if (clearance is null)
        {
            return;
        }

        var index = Documents.IndexOf(document);
        Documents[index] = document with { RequiredClearance = clearance.Value };
        Console.WriteLine("Гриф документа изменен. Proxy будет учитывать новое требование.");
    }

    private static SecurityClearance? SelectClearance()
    {
        var values = Enum.GetValues<SecurityClearance>();

        Console.WriteLine();
        Console.WriteLine("Грифы доступа:");
        for (var i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {values[i].ToDisplayName()}");
        }

        Console.Write("Введите номер грифа: ");
        if (!int.TryParse(Console.ReadLine(), out var number) || number < 1 || number > values.Length)
        {
            Console.WriteLine("Некорректный номер грифа.");
            return null;
        }

        return values[number - 1];
    }

    private static T? ReadByNumber<T>(IReadOnlyList<T> items) where T : class
    {
        if (!int.TryParse(Console.ReadLine(), out var number) || number < 1 || number > items.Count)
        {
            Console.WriteLine("Некорректный номер.");
            return null;
        }

        return items[number - 1];
    }

    private static void ShowUsers()
    {
        Console.WriteLine();
        Console.WriteLine("Пользователи из общего хранилища:");
        ConsoleUserPrinter.PrintShortList(SecurityUserRepository.GetAll());
    }

    private static void ShowDocuments()
    {
        Console.WriteLine();
        Console.WriteLine("Защищенные документы:");

        for (var i = 0; i < Documents.Count; i++)
        {
            var document = Documents[i];
            Console.WriteLine($"{i + 1}. {document.Code} - {document.Title}, гриф: {document.RequiredClearance.ToDisplayName()}");
        }
    }

    private static void WaitForEnter()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter, чтобы продолжить...");
        Console.ReadLine();
    }
}

public sealed record ProtectedDocument(
    string Code,
    string Title,
    string Content,
    SecurityClearance RequiredClearance);

// Subject: общий интерфейс реального объекта и заместителя.
public interface IDataStorage
{
    string ReadDocument(string documentCode);
}

// RealSubject: реальное хранилище отвечает только за выдачу данных.
public sealed class SecureDataStorage(IReadOnlyList<ProtectedDocument> documents) : IDataStorage
{
    public string ReadDocument(string documentCode)
    {
        var document = documents.FirstOrDefault(item => item.Code == documentCode);

        return document is null
            ? "Документ не найден."
            : $"Доступ к содержимому: {document.Content}";
    }
}

// Proxy: проверяет мандатный допуск до обращения к реальному объекту.
public sealed class AccessControlProxy(
    IDataStorage storage,
    SecurityUser user,
    IReadOnlyList<ProtectedDocument> documents) : IDataStorage
{
    public string ReadDocument(string documentCode)
    {
        var document = documents.FirstOrDefault(item => item.Code == documentCode);
        if (document is null)
        {
            return "Документ не найден.";
        }

        if (user.IsBlocked)
        {
            return "Доступ запрещен: учетная запись пользователя заблокирована.";
        }

        if (user.Clearance < document.RequiredClearance)
        {
            return $"Доступ запрещен: допуск \"{user.Clearance.ToDisplayName()}\" ниже грифа \"{document.RequiredClearance.ToDisplayName()}\".";
        }

        Console.WriteLine("Proxy разрешил доступ и передал запрос реальному хранилищу.");
        return storage.ReadDocument(documentCode);
    }
}
