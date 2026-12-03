# Handoff: Dependency Injection для Hitting Set

## Выполнено

- В `App.xaml.cs` создан composition root на `Microsoft.Extensions.DependencyInjection`.
- `IHittingSetRepository` и `IHittingSetService` зарегистрированы как singleton; главное окно и `AlgorithmViewModel` — как transient.
- Удалён parameterless-конструктор `HittingSetService`; репозиторий передаётся только через `IHittingSetRepository`.
- ViewModel и окна Hitting Set получают `IHittingSetService` через конструкторы. Окна, которым нужно runtime-сообщение, создаются через `ActivatorUtilities`.
- `BioAlgorithmViewModel` теперь зависит от `BioAlgorithm.Services.Contract`, а не от проекта с реализациями.
- Saver-классы и алгоритмические runners получают `IHittingSetRepository` через конструкторы; прямых `new HittingSetService()` и `new HittingSetRepository()` в solution не осталось.
- `dotnet build BioAlgorithm.Core.sln --no-restore` завершилась с 0 ошибок (252 существующих предупреждения).

## Следующий шаг

- Запустить WPF-приложение с локальной MSSQL и вручную проверить загрузку вкладок Hitting Set, запуск задачи и открытие дополнительных окон.
