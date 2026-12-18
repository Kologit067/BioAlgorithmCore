# Handoff: Hitting Set Algorithm With Group Status Panel

- В `HittingSetAlgorithmWithGroupControl` добавлена третья, автоматическая строка внутреннего `Grid` с горизонтальной status panel.
- Панель показывает `ExecutionState` и `TotalNumberRows`.
- В `HittingSetPerformanceAlgorithmWithGroupViewModel` добавлено свойство `TotalNumberRows`; оно получает число записей до группировки после выполнения запроса.
- Выполнены `dotnet format` для изменённых файлов и `dotnet build Presentation/BioAlgorithmViewModel/BioAlgorithmViewModel.csproj --no-restore`: 0 ошибок, 225 существующих предупреждений.
- Следующий шаг: открыть вкладку Hitting Set Master-Details, нажать Reload и проверить отображение статуса `Query completed.` и числа строк внизу формы.
