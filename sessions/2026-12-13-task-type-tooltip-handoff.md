# Handoff: Task Type ToolTip

- В `HittingSetInputDataControl.xaml` однострочная подсказка заголовка `Task Type` заменена многострочной.
- Описаны значения 0, 1, 2, 4, 8, 16 и 32; длинная строка для 32 переносится по ширине подсказки.
- Выполнены `dotnet format` и `dotnet build BioAlgorithm.Core/BioAlgorithm.Core.csproj --no-restore`: 0 ошибок, 605 предупреждений.
- Следующий шаг: при необходимости унифицировать тексты описаний Task Type в подсказках фильтров и заголовков.
