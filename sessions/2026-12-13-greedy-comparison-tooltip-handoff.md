# Handoff: GreedyComparison ToolTip

- В `HittingSetInputGreedyComparisonControl.xaml` однострочная подсказка заголовка `GreedyComparison` заменена прокручиваемой многострочной подсказкой.
- Добавлены легенда (`r`, `rgs`, `rgr`, `rgi`, `rgd`) и формулы с описаниями для кодов 0–15.
- Подсказка заголовка `Task Type` в этом же представлении сделана многострочной; описаны значения 0, 1, 2, 4, 8, 16 и 32.
- Выполнен `dotnet format`; XML-разметка проверена. `dotnet build` скомпилировал проект до копирования выходного файла, но завершился ошибкой MSB3021/MSB3027: запущенный `BioAlgorithm.Core.exe` удерживает `bin/Debug/net8.0-windows/BioAlgorithm.Core.exe`.
- Следующий шаг: закрыть запущенное приложение и повторить `dotnet build BioAlgorithm.Core/BioAlgorithm.Core.csproj --no-restore`.
