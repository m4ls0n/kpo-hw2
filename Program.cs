using FinancePatternsApp.Domain.Enums;
using FinancePatternsApp.Domain.Factories;
using FinancePatternsApp.Domain.ImportExport.ExportVisitors;
using FinancePatternsApp.Domain.ImportExport.Importers;
using FinancePatternsApp.Domain.Repositories;
using FinancePatternsApp.Domain.Services;
using FinancePatternsApp.Domain.Services.Analytics;
using FinancePatternsApp.Infrastructure;

class Program
{
    static void Main()
    {
        var c = new SimpleContainer();
        var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(dataDir);
        var accFile = Path.Combine(dataDir, "accounts.json");
        var catFile = Path.Combine(dataDir, "categories.json");
        var opFile  = Path.Combine(dataDir, "operations.json");

        c.Register<IAccountRepository>(_ => new CachedAccountRepository(new JsonAccountRepository(accFile)));
        c.Register<ICategoryRepository>(_ => new CachedCategoryRepository(new JsonCategoryRepository(catFile)));
        c.Register<IOperationRepository>(_ => new CachedOperationRepository(new JsonOperationRepository(opFile)));
        c.Register<IDomainFactory>(sp => new DomainFactory(sp.Get<IAccountRepository>(), sp.Get<ICategoryRepository>()));
        c.Register<IAnalyticsService>(sp => new AnalyticsService(sp.Get<IOperationRepository>()));
        c.Register<FinanceFacade>(sp => new FinanceFacade(sp.Get<IAccountRepository>(), sp.Get<ICategoryRepository>(), sp.Get<IOperationRepository>(), sp.Get<IDomainFactory>(), sp.Get<IAnalyticsService>()));

        var facade = c.Get<FinanceFacade>();

        string Ask(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine()!.Trim();
        }
        DateOnly AskDate(string prompt)
        {
            while (true)
            {
                var s = Ask(prompt + " (yyyy-MM-dd): ");
                if (DateOnly.TryParse(s, out var d))
                {
                    return d;
                }
                Console.WriteLine("Неверная дата.");
            } 
        }
        decimal AskMoney(string prompt)
        {
            while (true)
            {
                var s = Ask(prompt + ": ");
                if (decimal.TryParse(s, out var v) && v > 0)
                {
                    return v;
                }
                Console.WriteLine("Нужно положительное число.");
            }
        }
        Guid AskGuid(string prompt)
        {
            while (true)
            {
                var s = Ask(prompt + ": ");
                if (Guid.TryParse(s, out var g))
                {
                    return g;
                }
                Console.WriteLine("Неверный Guid.");
            }
        }
        FlowType AskFlow()
        {
            while (true)
            {
                var s = Ask("Тип (income/expense): ").ToLowerInvariant();
                if (s.StartsWith("i"))
                {
                    return FlowType.Income;
                }
                if (s.StartsWith("e"))
                {
                    return FlowType.Expense;
                }
                Console.WriteLine("Введите income или expense.");
            } 
        }

        void ListAccounts()
        {
            var list = facade.AllAccounts();
            if (list.Count == 0)
            {
                Console.WriteLine("Нет счетов.");
            }
            foreach (var a in list)
            {
                Console.WriteLine($"{a.Id} | {a.Name} | Баланс={a.Balance}");
            }
        }
        void ListCategories()
        {
            var list = facade.AllCategories();
            if (list.Count == 0)
            {
                Console.WriteLine("Нет категорий.");
            }
            foreach (var ccat in list)
            {
                Console.WriteLine($"{ccat.Id} | {ccat.Name} | {ccat.Type}");
            }
        }
        void ListOperations()
        {
            var list = facade.AllOperations();
            if (list.Count == 0)
            {
                Console.WriteLine("Нет операций.");
            }
            foreach (var o in list)
            {
                var acc = facade.GetAccount(o.BankAccountId)?.Name ?? "<?>";
                var cat = facade.GetCategory(o.CategoryId)?.Name ?? "<?>";
                var sign = o.Type == FlowType.Expense ? "-" : "+";
                Console.WriteLine($"{o.Id} | {o.Date:yyyy-MM-dd} | {acc} | {cat} | {sign}{o.Amount} | {o.Description}");
            }
        }

        void ExportData(){
            var accounts = facade.AllAccounts();
            var categories = facade.AllCategories();
            var operations = facade.AllOperations();
            IExportVisitor csv = new CsvExportVisitor();
            csv.Begin();
            foreach (var a in accounts)
            {
                csv.Visit(a);
            }
            foreach (var ccat in categories)
            {
                csv.Visit(ccat);
            }
            foreach (var op in operations)
            {
                csv.Visit(op);
            }
            File.WriteAllText(Path.Combine(dataDir, "export.csv"), csv.End());
            IExportVisitor json = new JsonExportVisitor();
            json.Begin();
            foreach (var a in accounts)
            {
                json.Visit(a);
            }
            foreach (var ccat in categories)
            {
                json.Visit(ccat);
            }
            foreach (var op in operations)
            {
                json.Visit(op);
            }
            File.WriteAllText(Path.Combine(dataDir, "export.json"), json.End());
            Console.WriteLine("Экспортировано в data/export.csv и data/export.json");
        }

        while(true){
            Console.WriteLine();
            Console.WriteLine("=== Учёт финансов — меню ===");
            Console.WriteLine("1) Создать счёт");
            Console.WriteLine("2) Список счетов");
            Console.WriteLine("3) Создать категорию");
            Console.WriteLine("4) Список категорий");
            Console.WriteLine("5) Добавить операцию");
            Console.WriteLine("6) Список операций");
            Console.WriteLine("7) Аналитика: сводка за период");
            Console.WriteLine("8) Аналитика: расходы по категориям");
            Console.WriteLine("9) Экспорт (CSV/JSON)");
            Console.WriteLine("10) Импорт операций (JSON строка)");
            Console.WriteLine("0) Выход");
            Console.Write("> "); 
            var cmd = Console.ReadLine()?.Trim();
            try
            {
                switch (cmd)
                {
                    case "1":
                        var name = Ask("Название счёта: ");
                        var acc = new FinancePatternsApp.Domain.Commands.TimedCommandDecorator<FinancePatternsApp.Domain.Entities.BankAccount>(new FinancePatternsApp.Domain.Commands.CreateAccountCommand(facade, name), (n, t) => Console.WriteLine($"[timing] {n} {t.TotalMilliseconds:F2} ms")).Execute();
                        Console.WriteLine($"Создан счёт: {acc.Id} | {acc.Name}");
                        break;
                    case "2":
                        ListAccounts();
                        break;
                    case "3":
                        var cname = Ask("Название категории: "); 
                        var ftype = AskFlow();
                        var cat = new FinancePatternsApp.Domain.Commands.TimedCommandDecorator<FinancePatternsApp.Domain.Entities.Category>(new FinancePatternsApp.Domain.Commands.CreateCategoryCommand(facade, cname, ftype), (n, t) => Console.WriteLine($"[timing] {n} {t.TotalMilliseconds:F2} ms")).Execute();
                        Console.WriteLine($"Создана категория: {cat.Id} | {cat.Name} | {cat.Type}");
                        break;
                    case "4":
                        ListCategories();
                        break;
                    case "5":
                        ListAccounts(); 
                        var accId = AskGuid("Guid счёта");
                        ListCategories(); 
                        var catId = AskGuid("Guid категории");
                        var type = AskFlow();
                        var amount = AskMoney("Сумма (>0)");
                        var date = AskDate("Дата"); 
                        var desc = Ask("Описание (опционально): ");
                        var op = new FinancePatternsApp.Domain.Commands.TimedCommandDecorator<FinancePatternsApp.Domain.Entities.Operation>(new FinancePatternsApp.Domain.Commands.AddOperationCommand(facade, accId, catId, type, amount, date, string.IsNullOrWhiteSpace(desc) ? null : desc), (n, t) => Console.WriteLine($"[timing] {n} {t.TotalMilliseconds:F2} ms")).Execute();
                        Console.WriteLine($"Добавлена операция: {op.Id}");
                        break;
                    case "6":
                        ListOperations();
                        break;
                    case "7":
                        ListAccounts();
                        var aId = AskGuid("Guid счёта");
                        var from = AskDate("С даты"); 
                        var to = AskDate("По дату");
                        var s = facade.Summary(aId, from, to); 
                        Console.WriteLine($"Доходы={s.Income}, Расходы={s.Expense}, Разница={s.Net}");
                        break;
                    case "8":
                        ListAccounts();
                        var aaId = AskGuid("Guid счёта");
                        var f = AskDate("С даты"); 
                        var t = AskDate("По дату");
                        var g = facade.GroupByCategory(aaId, f, t, FlowType.Expense);
                        if (g.Count == 0)
                        {
                            Console.WriteLine("Нет расходов.");
                        }
                        foreach (var kv in g)
                        {
                            var catName = facade.GetCategory(kv.Key)?.Name ?? kv.Key.ToString();
                            Console.WriteLine($"{catName}: {kv.Value}"); 
                        }
                        break;
                    case "9":
                        ExportData();
                        break;
                    case "10":
                        Console.WriteLine("Вставьте JSON-массив DTO операций, затем Enter и пустая строка:");
                        var lines = new List<string>();
                        while (true)
                        {
                            var line = Console.ReadLine();
                            if (string.IsNullOrEmpty(line))
                            {
                                break;
                            }
                            lines.Add(line); 
                        }
                        var json = string.Join("\n", lines);
                        new OperationJsonImporter(facade).Import(json); Console.WriteLine("Импорт выполнен.");
                        break;
                    case "0": 
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда."); 
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message); 
            }
        }
    }
}