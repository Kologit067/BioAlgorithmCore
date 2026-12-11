# Handoff: DataGrid Header ToolTips

- В пяти представлениях Hitting Set добавлен `DataGridTextColumn.HeaderStyle` со значением `ToolTip="-"` для всех столбцов без собственного стиля.
- В `HittingSetInputGroupControl.xaml` сохранены существующие информативные подсказки.
- Выполнены `dotnet format` для затронутых XAML и `dotnet build BioAlgorithm.Core/BioAlgorithm.Core.csproj --no-restore`: 0 ошибок, 605 предупреждений.
- Следующий шаг: заменить стандартные `"-"` на предметные описания, когда будет согласован словарь терминов столбцов.
