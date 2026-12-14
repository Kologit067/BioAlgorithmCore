# Handoff: Hitting Set Algorithm Pagination

- В `HittingSetControl.xaml`, используемом `HittingSetAlgorithmWindow`, поле `Top` заменено на `Page Size`; добавлено поле `Page Number`.
- В `HittingSetPerformanceViewModel` заданы значения по умолчанию: `PageSize = 1000`, `PageNumber = 1`.
- В `GetHittingSetPerformanceListAsync` удалено `TOP`, добавлено параметризованное `OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY`.
- Выполнены `dotnet format` и `dotnet build BioAlgorithm.Core/BioAlgorithm.Core.csproj --no-restore`: 0 ошибок, 256 предупреждений.
- Следующий шаг: при необходимости добавить кнопки перехода между страницами и валидацию положительных значений.
