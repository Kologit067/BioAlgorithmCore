# Handoff: Greedy Comparison Pagination

- В `HittingSetInputGreedyComparisonControl.xaml` поле `Top` заменено на `Page Size`, рядом добавлено поле `Page Number`.
- Форма использует существующие `HittingSetFilter.PageSize` и `HittingSetFilter.PageNumber`.
- В `GetInputDataGreedyComparisonsAsync` удалено `TOP`, добавлено параметризованное `OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY`.
- Выполнены `dotnet format` и `dotnet build BioAlgorithm.Core/BioAlgorithm.Core.csproj --no-restore`: 0 ошибок, 605 предупреждений.
- Следующий шаг: при необходимости добавить кнопки перехода между страницами и валидацию положительных значений.
