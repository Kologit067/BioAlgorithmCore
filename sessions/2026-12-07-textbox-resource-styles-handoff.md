# Handoff: общие стили TextBox

## Выполнено

- Создан `BioAlgorithm.Core/Resources/BioAlgorithmStyles.xaml`.
- В словаре определён стиль `textStyle` для `TextBox`: `Margin="2,2,2,2"` и `VerticalContentAlignment="Center"`.
- Добавлен неявный стиль на основе `textStyle`, поэтому все `TextBox` используют общие свойства без `Style`, `Margin` и `VerticalContentAlignment` в самих элементах.
- Словарь подключён через `App.xaml`.
- Добавлен неявный стиль `TextBlock` с `VerticalAlignment="Center"`; локальные значения удалены из элементов.
- Добавлен именованный `labelHeaderStyle` для заголовков и неявный стандартный стиль `Label` с `Margin="2,2,2,2"`.
- Заголовки Hitting Set переведены на именованный стиль там, где ранее использовали центрирование, жирный шрифт и Margin 5.
- Ко всем `Label` с `FontSize="16"` применён `labelHeaderStyle`.
- Удалён локальный стиль `TextBox` из `HittingSetAlgorithmCompareControl.xaml`.
- `dotnet build BioAlgorithm.Core.sln --no-restore` завершилась с 0 ошибками (656 существующих предупреждений).

## Следующий шаг

- При доступной локальной MSSQL запустить WPF-приложение и визуально проверить поля ввода на вкладках Hitting Set.
