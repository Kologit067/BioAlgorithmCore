# Handoff: Hitting Set Isomorphic Sort

- В `HittingSetInputDataViewModel` добавлен порядок `Isomorphic, HittingSetInputId` для `cbRPOrder`.
- Выбранный порядок уже передаётся в `IHittingSetService.GetHittingSetInputsAsync` и используется в `ORDER BY` запроса `HittingSetRepository`; SQL и MSSQL-схема не изменялись.
- Добавлен флажок `Isomorphic`: при его включении запрос выбирает только записи с `Isomorphic <> '0'` и `Isomorphic <> InputData`.
- Следующий шаг: в WPF включить `Isomorphic`, нажать Reload и убедиться, что в таблице нет значений `0` и значений, совпадающих с `InputData`.
