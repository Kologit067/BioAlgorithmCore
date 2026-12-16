# Handoff: Input Data Task Type Filter

- В `HittingSetInputDataControl` добавлен флажок `Show All`, связанный со свойством `ShowAllTaskTypes` во ViewModel.
- Если ни один флажок Task Type не выбран и `Show All` выключен, фактический SQL-запрос `GetHittingSetInputsAsync` добавляет условие `TypeTask = 0`.
- Если включён `Show All`, фильтр Task Type не добавляется в запрос.
- Следующий шаг: открыть форму входных данных, задать параметры поиска и проверить оба состояния `Show All`.
