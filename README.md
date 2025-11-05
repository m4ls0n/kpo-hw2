# КПО ДЗ-2 ОТЧЕТ

## 1) Общая идея решения

**Реализованный функционал:**
- CRUD по доменной модели:
  - создание/переименование/удаление счётов и категорий;
  - добавление/обновление/удаление операций
- **Корректный пересчёт баланса** счёта при добавлении/изменении/удалении операции
- **Аналитика**:
  - сводка за период: доходы, расходы, сальдо (`AnalyticsService.Summary`)
  - группировка расходов по категориям за период (`AnalyticsService.GroupByCategory`)
- **Импорт** операций (Template Method): JSON (поставляется)
- **Экспорт** (Visitor): CSV и JSON (файлы `data/export.csv`, `data/export.json`)
- **Decorator**: лог времени выполнения команд (создание счёта/категории, добавление операции)
- **Прокси** над репозиториями (Proxy) для экономии IO при повторных чтениях
- **Меню** в консоли для быстрой проверки всех сценариев
- **DI-контейнер** для подстановки реализаций

**Я запускал так:**
```bash
dotnet build "./FinancePatternsApp.csproj"
dotnet run   --project "./FinancePatternsApp.csproj"
```
Данные лежат в `./data/` (JSON-файлы)

---

## 2) SOLID и GRASP

### SOLID

- **S (Single Responsibility):**
  - `BankAccount/Category/Operation` — только состояние + небольшой доменный функционал
  - Репозитории (`Json*`, `InMemory*`, `Cached*`) — только хранение/кеш
  - `FinanceFacade` — композиция сценариев, инварианты баланса
  - `AnalyticsService` — только аналитика
  - Импортеры/экспортеры — только ввод/вывод
- **O (Open/Closed)** — лёгкая расширяемость без модификации:
  - хранилища меняются подстановкой других реализаций `I*Repository`
  - добавление новых импортёров через наследование `OperationImporterTemplate`
  - новые форматы экспорта — через новый `IExportVisitor`
- **L (Liskov Substitution)**:
  - `JsonAccountRepository`, `InMemoryAccountRepository`, `CachedAccountRepository` взаимозаменяемы через `IAccountRepository` и тп
- **I (Interface Segregation)**:
  - разбиение на `IReadRepository<T>`, `IWriteRepository<T>`, объединённых в `IRepository<T>`
- **D (Dependency Inversion)**:
  - `FinanceFacade`, `DomainFactory`, `AnalyticsService`, `Program` зависят от интерфейсов (`I*Repository`, `IDomainFactory`, `IAnalyticsService`)
  - конкретные реализации подставляет `Infrastructure/SimpleContainer`

### GRASP

- **Controller** — `FinanceFacade` агрегирует сценарии уровня приложения и инкапсулирует корректный пересчёт баланса
- **Information Expert** — 
  - `BankAccount.Apply` отвечает за изменение собственного баланса
  - агрегирование сумм вынесено в `AnalyticsService`
- **Creator** — `DomainFactory` создаёт корректные доменные объекты
- **Low Coupling / High Cohesion** — тонкие, сфокусированные классы; зависимость от абстракций; UI изолирован в `Program`
- **Polymorphism** — импортёры (JSON/CSV), репозитории (Json/InMemory/Cached) выбираются полиморфно через интерфейсы
- **Indirection** — `SimpleContainer` как прослойка между потребителями и реализациями
- **Pure Fabrication** — репозитории/экспортёры/импортёры — искусственные службы для снижения связности и повторного использования

---

## 3) Паттерны GoF

1. **Facade (Фасад)** — упрощённая точка входа в домен и сценарии  
   Класс: `Domain/Services/FinanceFacade.cs`  
   Зачем: клиентскому коду (меню/командам) не нужно знать детали репозиториев, фабрик и аналитики; фасад централизует инварианты (пересчёт баланса)

2. **Command (Команда)** — сценарии как объекты  
   Классы:  
   `Domain/Commands/CreateAccountCommand.cs`,  
   `CreateCategoryCommand.cs`, `AddOperationCommand.cs`.  
   Зачем: единый интерфейс `ICommand<T>`, возможность декорировать, логировать, собирать макросы

3. **Decorator (Декоратор)** — нефункциональные кросс-срезы  
   Класс: `Domain/Commands/TimedCommandDecorator.cs`.  
   Зачем: измерять и логировать время сценариев без изменения кода команд. (+условный пункт «Статистика времени» из задания)

4. **Template Method (Шаблонный метод)** — общий алгоритм импорта  
   База: `Domain/ImportExport/Importers/OperationImporterTemplate.cs`  
   Наследники: `OperationJsonImporter.cs`, `OperationCsvImporter.cs`
   Зачем: единый конвейер (parse - validate - save), разные форматы — только парсер

5. **Visitor (Посетитель)** — экспорт разных типов в единый поток  
   Интерфейс: `Domain/ImportExport/ExportVisitors/IExportVisitor.cs`  
   Реализации: `CsvExportVisitor.cs`, `JsonExportVisitor.cs`.  
   Зачем: отделить структуру данных от формата вывода; легко добавлять новые форматы

6. **Factory (Фабрика)** — создание валидных доменных объектов  
   Класс: `Domain/Factories/DomainFactory.cs` (интерфейс `IDomainFactory`)
   Зачем: единая точка инвариантов: положительная сумма, соответствие `Category.Type` и `Operation.Type`, существование счёта/категории

7. **Proxy (Прокси, Cache Proxy)** — кеширование чтений  
   Классы: `Domain/Repositories/Cached/CachedRepositoryProxy<T>.cs` и адаптеры  
   `CachedAccountRepository.cs`, `CachedCategoryRepository.cs`, `CachedOperationRepository.cs`.  
   Зачем: лениво загрузить и кешировать данные из файловых репозиториев для ускорения повторных операций чтения.

---

## 4) Карта модулей

- **Доменная модель** (`Domain/Entities`): `BankAccount`, `Category`, `Operation`
- **Репозитории**:
  - базовые: `Json/JsonFileRepository<T>.cs`, `InMemory/InMemoryRepository<T>.cs`
  - специализированные: `Json*/InMemory*`
  - кеш-прокси: `Cached*`
- **Фабрика** (`Domain/Factories`)
- **Фасад** (`Domain/Services/FinanceFacade.cs`)
- **Аналитика** (`Domain/Services/Analytics`)
- **Импорт/Экспорт** (`Domain/ImportExport`)
- **Команды и Декоратор** (`Domain/Commands`)
- **DI-контейнер** (`Infrastructure/SimpleContainer.cs`)
- **UI (меню)** (`Program.cs`)

---

## 5) Что изменил относительно ТЗ

- Полноценная обработка обновления операции с корректным откатом/применением эффекта на балансе
- Кеш-прокси поверх файловых репозиториев для ускорения
- В консольном меню — импорт JSON вставкой из терминала