# Handoff: Hitting Set Algorithm With Group Status Panel

- В `HittingSetAlgorithmWithGroupControl` добавлена третья, автоматическая строка внутреннего `Grid` с горизонтальной status panel.
- Панель показывает `ExecutionState` и `TotalNumberRows`.
- В `HittingSetPerformanceAlgorithmWithGroupViewModel` добавлено свойство `TotalNumberRows`; оно получает число записей до группировки после выполнения запроса.
- Выполнены `dotnet format` для изменённых файлов и `dotnet build Presentation/BioAlgorithmViewModel/BioAlgorithmViewModel.csproj --no-restore`: 0 ошибок, 225 существующих предупреждений.
- Следующий шаг: открыть вкладку Hitting Set Master-Details, нажать Reload и проверить отображение статуса `Query completed.` и числа строк внизу формы.

## Дополнение: visibility счётчика строк в четырёх формах

- В `HittingSetAlgorithmCompareControl`, `HittingSetAlgorithmControl`, `HittingSetAlgorithmGroupControl` и `HittingSetInputGroupControl` добавлены `TotalNumberRows` и условная видимость блока счётчика.
- Счётчик скрыт при создании формы и во время `Query running...`; он отображается после `Query completed.`, в том числе при значении `0`.
- ViewModel устанавливают число записей сразу после получения ответа сервиса.
- Сборка `BioAlgorithm.Core` успешна: 0 ошибок; имеются существующие предупреждения nullable.
- Следующий шаг: в каждой из четырёх форм нажать Reload и убедиться, что во время загрузки виден только статус, а после завершения показано число строк.

## Дополнение: счётчики строк в формах с paging

- В `HittingSetControl`, `HittingSetInputDataControl` и `HittingSetInputGreedyComparisonControl` status panel показывает `TotalNumberRows` и `NumberRowsOnPage` только после `Query completed.`.
- `TotalNumberRows` передаётся из SQL как `COUNT(*) OVER()` и поэтому учитывает все условия фильтра, но не `OFFSET/FETCH`; `NumberRowsOnPage` равен размеру загруженного списка.
- `HittingSetAlgorithmWindow` содержит `HittingSetControl`, поэтому использует ту же панель.
- Выполнены `dotnet format` и сборка `BioAlgorithm.Core`: 0 ошибок, 574 существующих предупреждения.
- Следующий шаг: задать `PageSize` меньше количества подходящих данных, нажать Reload и проверить, что `Total number of rows` больше `Rows on page`.
