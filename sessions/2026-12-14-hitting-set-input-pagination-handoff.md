# Handoff: Hitting Set Input Pagination

- В `HittingSetInputDataControl.xaml` поле `Top` заменено на `Page Size`, рядом добавлено поле `Page Number`.
- В `HittingSetFilterViewModel` и `HittingSetPerfomanceFilter` добавлены свойства `PageSize` и `PageNumber`; они переносятся mapping-ом.
- `GetHittingSetInputsAsync` использует параметризованный `OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY`.
- Значения по умолчанию: `PageSize = 1000`, `PageNumber = 1`. Свойство `Top` и другие экраны сохранены без изменения для обратной совместимости.
- Выполнены `dotnet format` и `dotnet build BioAlgorithm.Core/BioAlgorithm.Core.csproj --no-restore`: 0 ошибок, 605 предупреждений.
- Следующий шаг: при необходимости добавить кнопки перехода «предыдущая/следующая страница» и валидацию положительных значений.
