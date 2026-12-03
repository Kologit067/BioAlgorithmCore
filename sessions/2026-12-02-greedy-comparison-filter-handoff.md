# Handoff: фильтр сравнения жадных алгоритмов

## Выполнено

- Логика подготовки битовых `TaskTypeFilter` и `GreedyComparisonFilter` перенесена из `RefreshHittingSetInputListAction` в `HittingSetService.GetInputDataGreedyComparisonsAsync`.
- Контракт `IHittingSetService` расширен параметрами состояний фильтров; ViewModel передаёт только значения UI и сортировку.
- `dotnet build Presentation/BioAlgorithmViewModel/BioAlgorithmViewModel.csproj --no-restore` завершилась с 0 ошибок (585 существующих предупреждений).

## Следующий шаг

По тому же шаблону перенести оставшуюся подготовку фильтров из других методов ViewModel в service level.
