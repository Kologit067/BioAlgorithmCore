# Журнал проекта

Новые записи добавлять сверху, старую историю не переписывать.

## 2026-12-07

Для всех `Label` с `FontSize="16"` применён `labelHeaderStyle`.

В общий словарь стилей добавлены заголовочный и стандартный стили `Label`; заголовки Hitting Set применяют именованный стиль.

Словарь ресурсов переименован в `BioAlgorithmStyles.xaml`; для `TextBlock` добавлено общее вертикальное выравнивание по центру, локальные значения удалены.

Стили `TextBox` вынесены в общий словарь ресурсов; локальные `Margin`, `VerticalContentAlignment` и стили удалены из XAML. Сборка решения успешна (0 ошибок, 656 существующих предупреждений).

## 2026-12-03

В WPF добавлен `Microsoft.Extensions.DependencyInjection`: `IHittingSetRepository` и `IHittingSetService` зарегистрированы как singleton, а ViewModel и окна Hitting Set получают сервис и репозиторий через конструкторы; сборка успешна.

## 2026-12-02

Подготовка фильтра сравнения жадных алгоритмов перенесена из ViewModel в `HittingSetService`; сборка успешна.

## 2026-11-30

ViewModel Hitting Set освобождены от прямых обращений к репозиторию; доступ к данным идёт через `IHittingSetService`, сборка успешна.

Добавлены контракты для всех классов `BioAlgorithm.Services`; ViewModel переведены на `IHittingSetService`.

## 2026-11-27

Создали первый handoff в `sessions/`.

## 2026-11-27

Создали структуру памяти: AGENTS.md, wiki/, sessions/.
