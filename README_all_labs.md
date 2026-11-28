# ООП, Модуль 3 — лабораторні 3.1–3.5 (варіант 4, рівень «добре»)

Номер у списку — 19, варіантів 15, тому варіант **4** (19 − 15).

Платформа: **.NET 10** (Visual Studio 2026 / VS Code з C# Dev Kit або `dotnet` CLI, SDK 10.0). Кожна лабораторна — окреме рішення (`.sln`).

```
OOP_Labs_V4/
├── Lab3_1/  Lab3_1.sln   Файли, потоки, зв'язки між сутностями
│   ├── Lab3_1.App/        сутності, маппери, сервіси, ConsoleMenu, people.txt
│   ├── Lab3_1.Storage/    окремий проєкт: лише читання/запис файлу
│   └── ClassDiagram.md    діаграма класів (Mermaid) + пояснення принципів
├── Lab3_2/  Lab3_2.sln   Колекції та узагальнене бінарне дерево
├── Lab3_3/  Lab3_3.sln   Серіалізація + 3-рівнева архітектура
│   ├── Lab3_3.Serialization/  частина 1: Binary, XML, JSON, Custom
│   ├── Lab3_3.DAL/            EntityContext<T>, JSON-провайдер, сутності
│   ├── Lab3_3.BLL/            EntityService<T>, StudentService, власні винятки, валідація
│   └── Lab3_3.PL/             Program (лише MainMenu()), Menu, data/*.json
├── Lab3_4/  Lab3_4.sln   Делегати, події, лямбда-вирази
│   ├── Lab3_4.Components/     BoundedQueue<T> + QueueOverflowEventArgs<T>
│   └── Lab3_4.App/            сортування через делегат, обробники подій
└── Lab3_5/  Lab3_5.sln   Модульне тестування (xUnit)
    ├── Lab3_5.DAL / Lab3_5.BLL / Lab3_5.PL
    ├── Lab3_5.Tests/          тести AAA, заглушка сховища (stub)
    └── coverlet.runsettings   покриття лише для BLL
```

## Що реалізовано за варіантом 4

| Лаба | Завдання варіанта | Де в коді |
|---|---|---|
| 3.1 | Student (прізвище, ім'я, курс, студ. квиток, служба в армії → військовий квиток) + FootballPlayer, Lawyer; уміння «декламувати вірші»; кількість студентів 5-го курсу, які служили, з даними з файлу | `Domain/*`, `Services/StudentAnalytics.cs`, пункт меню 8 |
| 3.2 | Коло: колір заповнення, колір контуру, радіус; площа, довжина кола, інформація; 6 об'єктів; дерево з прямим обходом (preorder) | `Models/Circle.cs`, `Collections/BinaryTree.cs` |
| 3.3 ч.1 | Коло, 6 об'єктів; масив і колекція; Binary, XML, JSON, Custom | `Lab3_3.Serialization` |
| 3.3 ч.2 | Таблиця 2, варіант 4 (як у 3.1), JSON, власні винятки | `Lab3_3.DAL/BLL/PL` |
| 3.4 | Сортування масиву символів за спаданням через делегат (анонімний метод **і** лямбда); черга з обмеженою ємністю; подія «Переповнення черги» | `Delegates/SortingDemo.cs`, `BoundedQueue.cs` |
| 3.5 | Student + операція варіанта (5-й курс, служба в армії / військова підготовка) + уміння «декламувати вірші»; модульні тести | `Lab3_5.BLL`, `Lab3_5.Tests` |

Пояснення до окремих рішень:
- **3.1.** Колекції заборонені, тому скрізь використовуються масиви (`ArrayUtils`). Записи всіх типів зберігаються в одному файлі у форматі із завдання. Формат квитків перевіряється регулярними виразами: студентський `KB123456`, військовий `АА123456`, ліцензія гравця `FP-123456`, свідоцтво адвоката `UA12345`.
- **3.3.** Бінарна серіалізація зроблена через `BinaryWriter`/`BinaryReader`. `BinaryFormatter` застарілий і небезпечний, а з .NET 9 його вилучено. Користувацька серіалізація — власний текстовий формат `CIRCLE|колір|контур|радіус`. Винятки генеруються в BLL, а обробляються в меню PL.
- **3.5.** Сервіс отримує `IStudentStorage` через конструктор, тож тести працюють із заглушкою `InMemoryStudentStorage` без файлів.

## Запуск

```bash
cd Lab3_1 && dotnet run --project Lab3_1.App
cd Lab3_2 && dotnet run --project Lab3_2
cd Lab3_3 && dotnet run --project Lab3_3.Serialization   # частина 1
cd Lab3_3 && dotnet run --project Lab3_3.PL              # частина 2
cd Lab3_4 && dotnet run --project Lab3_4.App
cd Lab3_5 && dotnet run --project Lab3_5.PL
```

У Visual Studio: відкрийте `.sln` → ПКМ на консольному проєкті → *Set as Startup Project* → F5.

Демо-дані (`people.txt`, `data/*.json`, `students.json`) під час збірки копіюються в каталог `bin/...`, і програма працює саме з цими копіями.

## Тести та покриття (3.5)

```bash
cd Lab3_5
dotnet test
dotnet test --settings coverlet.runsettings --collect:"XPlat Code Coverage"

# HTML-звіт (один раз встановити інструмент):
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"Lab3_5.Tests/TestResults/*/coverage.cobertura.xml" -targetdir:coverage -reporttypes:Html
# відкрити coverage/index.html
```

У Visual Studio Enterprise можна скористатися *Test → Analyze Code Coverage for All Tests*.

Тести написано так, щоб покрити всі рядки й гілки `Lab3_5.BLL`: модель, валідатор, маппер, сервіс і винятки.
