# Handoff: Hitting Set Isomorphic Sort

- В `HittingSetInputDataViewModel` добавлен порядок `Isomorphic, Dimension, NumberOfSet, Step, HittingSetInputId` для `cbRPOrder`.
- Выбранный порядок уже передаётся в `IHittingSetService.GetHittingSetInputsAsync` и используется в `ORDER BY` запроса `HittingSetRepository`; SQL и MSSQL-схема не изменялись.
- Следующий шаг: в WPF выбрать новый вариант в `Sort`, нажать Reload и убедиться, что записи сгруппированы по значению `Isomorphic`.
