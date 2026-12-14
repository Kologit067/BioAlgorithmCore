# Handoff: DataGrid Bounds

- В `HittingSetInputDataControl.xaml` у корневого `InputDataGrid` удалён `Margin="0,0,-154,0"`.
- Исправление возвращает правую границу DataGrid и вертикальный скроллбар в видимую область окна.
- `dotnet format` выполнен; XAML корректен. `dotnet build` не завершился: Visual Studio и запущенный BioAlgorithm.Core удерживают выходные DLL.
- Следующий шаг: остановить отладку/закрыть приложение, затем повторить `dotnet build BioAlgorithm.Core/BioAlgorithm.Core.csproj --no-restore` и визуально проверить правый край таблицы.
