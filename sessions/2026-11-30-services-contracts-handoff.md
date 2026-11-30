# Handoff: контракты BioAlgorithm.Services

## Выполнено

- Для `HittingSetAlgorithmRunner`, `HittingSetAlgorithmDbRunner` и `HittingSetAlgorithmStepRunner` добавлены интерфейсы в `BioAlgorithm.Services.Contract`.
- `HittingSetService` дополнен отсутствовавшим контрактным методом `DefineGreedyComparisonAsync`.
- Все классы `BioAlgorithm.Services` реализуют одноимённые интерфейсы; ViewModel используют `IHittingSetService` для обращений к сервису.
- Проверена сборка `BioAlgorithmViewModel`: 0 ошибок, 234 существующих nullable-предупреждения.

## Следующий шаг

При следующем рефакторинге выделить фабрику или DI-композицию, чтобы убрать создание `new HittingSetService(...)` из ViewModel.
