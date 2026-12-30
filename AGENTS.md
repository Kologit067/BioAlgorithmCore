# AGENTS.md

## Что это за проект

Проект посвящён исследованию задачи дискретной оптимизации Hitting Set (множество представителей). В нём разрабатываются и запускаются алгоритмы на различных входных данных, результаты вычислений сохраняются в базе данных, а WPF-интерфейс по MVVM предоставляет средства для запуска алгоритмов и работы с результатами.

## Текущая цель

- Главная цель: разработать эффективные алгоритмы Hitting Set, подтвердить их эффективность экспериментами, сравнивать решения на различных входных данных и предоставить удобную WPF-систему для запуска и анализа вычислений.
- Сейчас работаем над: рефакторингом `Services/BioAlgorithm.Services/BioAlgorithm.Services.csproj`; все обращения к классам этого проекта извне должны выполняться через интерфейсы из контрактного проекта.
- Готово считается, когда: для классов `BioAlgorithm.Services` не остаётся внешних обращений напрямую, все нужные контракты выражены интерфейсами, а решение собирается без ошибок.

## Стек

- ОС: Windows.
- Технологии: .NET 8, WPF, MVVM, MSSQL, ADO.NET.
- Как запустить локально: настроить доступ к MSSQL в локальной конфигурации, затем открыть `BioAlgorithm.Core.sln` в Visual Studio или выполнить `dotnet run --project BioAlgorithm.Core/BioAlgorithm.Core.csproj` из корня репозитория.

## Область текущих работ

Не анализировать и не изменять без отдельного запроса следующие проекты, не относящиеся к текущим задачам:

- `Algorithm/Exponential/DNAMapping/DNAMapping.csproj`
- `Algorithm/Exponential/FindingRegulatoryMotifs/FindingRegulatoryMotifs.csproj`
- `Algorithm/Polynomial/Sorting/CompareSort/CompareSort.csproj`
- `Algorithm/Polynomial/Strings/ExactStringCompare/ExactStringCompare.csproj`
- `BioAlgorithm.API/BioAlgorithm.API.csproj`

## Правила работы

- Перед изменениями сначала кратко объясни план.
- Не переписывай весь проект без необходимости.
- Не удаляй файлы, если пользователь явно не попросил.
- После изменений скажи, какие файлы изменены и как проверить результат.
- Если задача неясна — задай 1-3 конкретных вопроса.

## Запреты и безопасность

- Не записывай API-ключи, пароли, токены в `AGENTS.md`, `wiki/` или `sessions/`.
- Секреты — только в `.env` (и `.env` должен быть в `.gitignore`).
- Не отправляй приватные данные во внешние сервисы без разрешения пользователя.
- Не ломай существующую схему MSSQL и не удаляй накопленные результаты экспериментов.

## Память проекта

- Журнал работ: `wiki/log.md`
- Решения: `wiki/decisions.md`
- Последний handoff: самый свежий файл в `sessions/`

## Ритуал handoff

В конце каждой сессии:

1. Обнови файл `sessions/YYYY-MM-DD-topic-handoff.md`.
2. Добавь одну короткую запись в `wiki/log.md`.
3. Укажи следующий конкретный шаг.

## C# Coding Style & Formatting

### General & Tooling
- Follow standard Microsoft C# coding conventions and project `.editorconfig`.
- Always run `dotnet format` before finishing a task to ensure compliance.
- Target modern C# (C# 12/13) features where appropriate (primary constructors, collection expressions, pattern matching).

### Naming Conventions
- **PascalCase**: Classes, records, structs, interfaces (prefix with `I`), methods, properties, constants, public fields, namespaces.
- **camelCase**: Local variables, method parameters.
- **_camelCase**: Private instance fields (prefix with underscore `_`).
- **Async methods**: Always suffix with `Async` (e.g., `GetUserByIdAsync`).

### Layout & Syntax
- **Braces**: Use Allman style (opening and closing braces on a new line) for all blocks, including single-line `if`/`else`/`for`/`foreach` statements.
- **Indentation**: 4 spaces, no tabs.
- **Namespaces**: Use file-scoped namespaces (`namespace MyProject.Services;`).
- **Types**: Prefer explicit types (`int`, `string`) for built-in types; use `var` only when the type is obvious from the right-hand side (e.g., `var user = new User();`).
- **Nullability**: Nullable reference types (`#nullable enable`) are enabled. Avoid null-forgiving operator (`!`) unless strictly justified.
- **Modifiers**: Always explicitly specify access modifiers (`private`, `public`, `internal`). Order modifiers consistently (`public static readonly`).

### Best Practices
- Prefer expression-bodied members (`=>`) only for simple single-line methods and properties if length of statement <= 50 symbols.
- Use `string.Empty` instead of `""`.
- Place `using` directives at the top of the file outside the namespace, sorted alphabetically with `System.*` namespaces first.
- Keep methods concise and focused on a single responsibility.


### Tests
- Divide each test into three sections marked with `// arrange.`, `// act.`, and `// assert.` comments.
