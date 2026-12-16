# Handoff: Greedy Comparison Task Type Filter

- В `HittingSetInputGreedyComparisonControl` добавлен флажок `Show All`, связанный со свойством `ShowAllTaskTypes` во ViewModel.
- Если ни один флажок Task Type не выбран и `Show All` выключен, запрос добавляет условие `TypeTask = 0`.
- Если включён `Show All`, фильтр Task Type не добавляется в запрос.
- Следующий шаг: открыть форму, задать Dimension, NumberOfSet и MaxCount, затем проверить оба состояния флажка `Show All`.
