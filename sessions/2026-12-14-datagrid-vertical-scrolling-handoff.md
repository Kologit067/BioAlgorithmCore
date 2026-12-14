# Handoff: DataGrid Vertical Scrolling

- В общий неявный стиль `DataGrid` в `BioAlgorithmStyles.xaml` добавлено `ScrollViewer.VerticalScrollBarVisibility="Auto"`; 11 локальных повторений в представлениях Hitting Set удалены.
- Вертикальная полоса прокрутки появляется только когда содержимое не помещается в доступную высоту.
- Выполнены `dotnet format` и `dotnet build BioAlgorithm.Core/BioAlgorithm.Core.csproj --no-restore`: 0 ошибок, 605 предупреждений.
- Следующий шаг: при необходимости настроить горизонтальную прокрутку и ширины столбцов для самых широких таблиц.
