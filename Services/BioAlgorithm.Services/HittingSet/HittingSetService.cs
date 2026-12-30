using AlgorithmHittingSet;
using AlgorithmHittingSet.BinaryTreeEnumeration;
using AlgorithmHittingSet.BranchAndBound;
using AlgorithmHittingSet.Greedy;
using AlgorithmHittingSet.TriangleEnumeration;
using AlgorithmHittingSet.TriangleEnumeration.SelectElement;
using BaseContract.Interfaces;
using BioAlgorithm.Data.Contract.Enums;
using BioAlgorithm.Data.Contract.HittingSet.Data.Contract;
using BioAlgorithm.Data.Contract.HittingSet.Data.Contract.Interfaces;
using BioAlgorithm.Services.Contract;
using BioAlgorithmModel.BipartiteGraphModel;
using GraphLib;
using HittingSet.Data.Contract;
using IsomorphismGraph;
using Microsoft.Identity.Client;

namespace BioAlgorithm.Services.HittingSet
{
    //----------------------------------------------------------------------------------------------------------------------
    // class HittingSetService
    //----------------------------------------------------------------------------------------------------------------------
    public class HittingSetService : IHittingSetService
    {
        private readonly IHittingSetRepository hittingSetRepository;
        private readonly object _algorithmDimensionsCacheLock = new();
        private Task<HittingSetAlgorithWithDimension[]>? _algorithmDimensionsTask;
        private DateTime _algorithmDimensionsCacheExpiresAt;
        private static readonly TimeSpan AlgorithmDimensionsCacheLifetime = TimeSpan.FromMinutes(5);
        //----------------------------------------------------------------------------------------------------------------------
        public HittingSetService(IHittingSetRepository hittingSetRepository)
        {
            this.hittingSetRepository = hittingSetRepository;
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<string> ExecuteTaskAsync(KindOfInputTaskEnum kindOfInputTask, int? dimension, int? numberOfSet, long? maxCount)
        {
            string error;
            string executionState = string.Empty;

            if (dimension.HasValue && numberOfSet.HasValue)
            {
                switch (kindOfInputTask)
                {
                    case KindOfInputTaskEnum.Isomorphism:
                        error = await TestIsomorphismAsync(string.Empty,
                            dimension.Value,
                            numberOfSet.Value,
                            maxCount ?? 0, false);
                        executionState = !string.IsNullOrEmpty(error) ? $"Test calculation failed: {error}" : "Test calculation completed";
                        break;
                    case KindOfInputTaskEnum.IsomorphismByPart:
                        error = await TestIsomorphismAsync(string.Empty,
                            dimension.Value,
                            numberOfSet.Value,
                            maxCount ?? 0, true);
                        executionState = !string.IsNullOrEmpty(error) ? $"Test calculation failed: {error}" : "Test calculation completed";
                        break;
                    case KindOfInputTaskEnum.DefineTypeTask:
                        error = await DefineTaskTypeAsync(string.Empty,
                            dimension.Value,
                            numberOfSet.Value,
                            maxCount ?? 0);
                        executionState = !string.IsNullOrEmpty(error) ? $"Task failed: {error}" : "Task completed";
                        break;
                    case KindOfInputTaskEnum.DefineGreedyComparison:
                        error = await DefineGreedyComparisonAsync(string.Empty,
                            dimension.Value,
                            numberOfSet.Value,
                            maxCount ?? 0);
                        executionState = !string.IsNullOrEmpty(error) ? $"Task failed: {error}" : "Task completed";
                        break;
                }
            }
            return executionState;
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<string> TestIsomorphismAsync(string algorithmName, int dimension, int numberOfSet, long maxCount, bool isBipart = false)
        {
            string error = string.Empty;
            try
            {
                HittingSetPerfomanceFilter hittingSetPerfomanceFilterDto = new HittingSetPerfomanceFilter
                {
                    Algorithm = algorithmName,
                    Dimension = dimension,
                    NumberOfSet = numberOfSet,
                    MaxCount = maxCount
                };
                await hittingSetRepository.ClearIsomorphicAsync(hittingSetPerfomanceFilterDto, isBipart);
                List<HittingSetInputDao> items = await hittingSetRepository.GetHittingSetInputsAsync(hittingSetPerfomanceFilterDto, "InputDataShort");
                if (!isBipart)
                {
                    items.ForEach(item =>
                    {
                        item.Isomorphic = null;
                        item.IsomorphismResult = null;
                    });
                }
                else
                {
                    items.ForEach(item =>
                    {
                        item.Isomorphic = null;
                        item.IsomorphismBipartResult = null;
                    });
                }
                for (int i = 0; i < items.Count; i++)
                {
                    HittingSetInputDao itemOut = items[i];
                    MultiGraph graph1 = new MultiGraph(itemOut.InputData);
                    BipartiteGraph bipartiteGraph1 = new BipartiteGraph(itemOut.InputData);
                    if (itemOut.Isomorphic == null)
                    {
                        for (int j = i; j < items.Count; j++)
                        {
                            HittingSetInputDao itemIn = items[j];
                            if (itemIn.Isomorphic == null)
                            {
                                bool result = true;
                                if (i != j)
                                {
                                    MultiGraph graph2 = new MultiGraph(itemIn.InputData);
                                    BipartiteGraph bipartiteGraph2 = new BipartiteGraph(itemIn.InputData);
                                    if (!isBipart)
                                    {
                                        IsomorphismMultiGraph algorithm = new IsomorphismMultiGraph(graph1, graph2);
                                        result = algorithm.IsIsomorphic();
                                        if (result)
                                        {
                                            itemIn.Isomorphic = itemOut.InputData;
                                            error = await hittingSetRepository.UpdateIsomorphicAsync(itemIn.HittingSetInputId, itemOut.InputData, algorithm.ShowFullString, false);
                                        }
                                    }
                                    else
                                    {
                                        IsomorphismBipartGraph algorithm = new IsomorphismBipartGraph(bipartiteGraph1, bipartiteGraph2);
                                        result = algorithm.IsIsomorphic();
                                        if (result)
                                        {
                                            itemIn.Isomorphic = itemOut.InputData;
                                            error = await hittingSetRepository.UpdateIsomorphicAsync(itemIn.HittingSetInputId, itemOut.InputData, algorithm.ShowFullString, true);
                                        }
                                    }
                                }
                                else
                                    error = await hittingSetRepository.UpdateIsomorphicAsync(itemIn.HittingSetInputId, itemIn.InputData, "", false);
                            }
                            if (!string.IsNullOrEmpty(error))
                            {
                                return error;
                            }
                        }
                    }
                }
                error = await hittingSetRepository.CompleteUpdateIsomorphicAsync(isBipart);
            }
            catch (Exception e)
            {
                return e.Message;
            }
            return error;
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<string> DefineTaskTypeAsync(string algorithmName, int dimension, int numberOfSet, long maxCount)
        {
            string error = string.Empty;
            try
            {
                HittingSetPerfomanceFilter hittingSetPerfomanceFilterDto = new HittingSetPerfomanceFilter
                {
                    Algorithm = algorithmName,
                    Dimension = dimension,
                    NumberOfSet = numberOfSet,
                    MaxCount = maxCount
                };
                await hittingSetRepository.ClearTaskTypeAsync(hittingSetPerfomanceFilterDto);
                List<HittingSetInputDao> items = await hittingSetRepository.GetHittingSetInputsAsync(hittingSetPerfomanceFilterDto, "InputDataShort");
                items.ForEach(item =>
                {
                    item.TypeTask = 0;
                });
                for (int i = 0; i < items.Count; i++)
                {
                    HittingSetInputDao itemOut = items[i];
                    MultiGraph graph = new MultiGraph(itemOut.InputData);
                    //                    BipartiteGraph bipartiteGraph1 = new BipartiteGraph(itemOut.InputData);
                    int taskType = graph.DefineType();
                    items[i].TypeTask = taskType;
                    error = await hittingSetRepository.UpdateTypeTaskAsync(items[i].HittingSetInputId, items[i].TypeTask);
                    if (!string.IsNullOrEmpty(error))
                    {
                        return error;
                    }
                }
                error = await hittingSetRepository.CompleteUpdateTypeTaskAsync();
            }
            catch (Exception e)
            {
                return e.Message;
            }
            return error;
        }

        //----------------------------------------------------------------------------------------------------------------------
        public async Task<string> DefineGreedyComparisonAsync(string algorithmName, int dimension, int numberOfSet, long maxCount)
        {
            InvalidateHittingSetAlgorithmDimensionsCache();
            string error = string.Empty;
            try
            {
                List<(string Algorithname, int Count)> nameList = await hittingSetRepository.GetGeedyAlgorithmGroupDimensionsAsync(dimension, numberOfSet, maxCount);
                if (nameList.Count < 5)
                {
                    if (maxCount == 0)
                    {
                        List<IHittingSetAlgorithm> hittingSetAlgorithms = new List<IHittingSetAlgorithm>()
                        {
                            new HittingSetBranchAndBoundByValue(dimension),
                            new HittingSetGreedySimple(),
                            new HittingSetGreedyImprove(),
                            new HittingSetGreedyRelation(),
                            new HittingSetGreedyImproveRD()

                        };

                        HittingSetAlgorithmRunner enumeration = new HittingSetAlgorithmRunner(hittingSetAlgorithms, hittingSetRepository, dimension, numberOfSet, 1000, 1, 1);
                        await enumeration.ExecuteAsync();

                    }
                    else
                    {
                        List<IHittingSetAlgorithm> hittingSetAlgorithms = new List<IHittingSetAlgorithm>()
                        {
                            new HittingSetBranchAndBoundByValue(dimension),
                            new HittingSetGreedySimple(),
                            new HittingSetGreedyImprove(),
                            new HittingSetGreedyRelation(),
                            new HittingSetGreedyImproveRD()

                        };
                        HittingSetAlgorithmStepRunner enumerationStep = new HittingSetAlgorithmStepRunner(hittingSetAlgorithms, hittingSetRepository,
    "SkipEnumerationBigInteger", "Without Matrix", dimension, numberOfSet, maxCount, 1000, 1, 1);
                        await enumerationStep.ExecuteAsync();

                    }
                }
                await hittingSetRepository.SetGeedyComparisonAsync(dimension, numberOfSet, maxCount);
            }
            catch (Exception e)
            {
                return e.Message;
            }
            finally
            {
                InvalidateHittingSetAlgorithmDimensionsCache();
            }
            return error;
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<List<HittingSetAlgorithmGroup>> GetAlgorithmsAsync()
        {
            return await hittingSetRepository.GetAlgorithmsAsync();
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<IEnumerable<HittingSetAlgorithWithDimension>> GetHittingSetAlgorithmWithDimensionsAsync()
        {
            Task<HittingSetAlgorithWithDimension[]> task;
            lock (_algorithmDimensionsCacheLock)
            {
                if (_algorithmDimensionsTask == null ||
                    (_algorithmDimensionsTask.IsCompletedSuccessfully && DateTime.UtcNow >= _algorithmDimensionsCacheExpiresAt))
                {
                    _algorithmDimensionsTask = LoadAlgorithmDimensionsAsync();
                    _algorithmDimensionsCacheExpiresAt = DateTime.UtcNow.Add(AlgorithmDimensionsCacheLifetime);
                }
                task = _algorithmDimensionsTask;
            }

            try
            {
                HittingSetAlgorithWithDimension[] items = await task.ConfigureAwait(false);
                return items.Select(item => new HittingSetAlgorithWithDimension
                {
                    Algorithm = item.Algorithm,
                    NumberOfSet = item.NumberOfSet,
                    Dimension = item.Dimension,
                    MaxCount = item.MaxCount,
                    Step = item.Step
                }).ToArray();
            }
            catch
            {
                lock (_algorithmDimensionsCacheLock)
                {
                    if (ReferenceEquals(_algorithmDimensionsTask, task))
                    {
                        _algorithmDimensionsTask = null;
                    }
                }
                throw;
            }
        }

        private async Task<HittingSetAlgorithWithDimension[]> LoadAlgorithmDimensionsAsync()
        {
            IEnumerable<HittingSetAlgorithWithDimension> items = await hittingSetRepository.GetHittingSetAlgorithmWithDimensionsAsync().ConfigureAwait(false);
            return items.ToArray();
        }

        public void InvalidateHittingSetAlgorithmDimensionsCache()
        {
            lock (_algorithmDimensionsCacheLock)
            {
                _algorithmDimensionsTask = null;
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<List<HittingSetAlgorithmGroupDimension>> GetHittingSetAlgorithmGroupDimensionsAsync(string order)
        {
            return await hittingSetRepository.GetHittingSetAlgorithmGroupDimensionsAsync(order);
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<List<HittingSetInputGroup>> GetHittingSetInputGroupsAsync(string order)
        {
            return await hittingSetRepository.GetHittingSetInputGroupAsync(order);
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<List<HittingSetPerfomance>> GetHittingSetPerformanceListAsync(HittingSetPerfomanceFilter hittingSetPerfomanceFilter, string order)
        {
            return await hittingSetRepository.GetHittingSetPerformanceListAsync(hittingSetPerfomanceFilter, order);
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<List<InputDataGreedyComparison>> GetInputDataGreedyComparisonsAsync(HittingSetPerfomanceFilter? hittingSetPerfomanceFilter,
            bool taskTypeFilter1, bool taskTypeFilter2, bool taskTypeFilter4, bool taskTypeFilter8, bool taskTypeFilter16, bool taskTypeFilter32,
            bool showAllTaskTypes,
            bool greedyImproveRDFilter, bool greedyImproveFilter, bool greedyRelationFilter, bool greedySimpleFilter,
            string order)
        {
            int taskTypeFilter = 0;
            if (taskTypeFilter1)
                taskTypeFilter |= 1;
            if (taskTypeFilter2)
                taskTypeFilter |= 2;
            if (taskTypeFilter4)
                taskTypeFilter |= 4;
            if (taskTypeFilter8)
                taskTypeFilter |= 8;
            if (taskTypeFilter16)
                taskTypeFilter |= 16;
            if (taskTypeFilter32)
                taskTypeFilter |= 32;

            int greedyComparisonFilter = 0;
            if (greedyImproveRDFilter)
                greedyComparisonFilter |= 1;
            if (greedyImproveFilter)
                greedyComparisonFilter |= 2;
            if (greedyRelationFilter)
                greedyComparisonFilter |= 4;
            if (greedySimpleFilter)
                greedyComparisonFilter |= 8;

            if (hittingSetPerfomanceFilter != null)
            {
                hittingSetPerfomanceFilter.TaskTypeFilter = taskTypeFilter;
                hittingSetPerfomanceFilter.ApplyTaskTypeFilter = !showAllTaskTypes;
                hittingSetPerfomanceFilter.GreedyComparisonFilter = greedyComparisonFilter;
            }

            return await hittingSetRepository.GetInputDataGreedyComparisonsAsync(hittingSetPerfomanceFilter, order);
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<List<HittingSetPerfomanceCompare>> GetHittingSetPerformanceCompareListAsync(HittingSetPerfomanceCompareFilter hittingSetPerfomanceCompareFilter)
        {
            return await hittingSetRepository.GetHittingSetPerformanceCompareListAsync(hittingSetPerfomanceCompareFilter);
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<string?> DeleteHittingSetAlgorithmAsync(HittingSetAlgorithmGroup algorithm)
        {
            InvalidateHittingSetAlgorithmDimensionsCache();
            try
            {
                return await hittingSetRepository.DeleteHittingSetAlgorithmAsync(algorithm);
            }
            finally
            {
                InvalidateHittingSetAlgorithmDimensionsCache();
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<string?> DeleteHittingSetAlgorithmGroupAsync(HittingSetAlgorithmGroupDimension algorithmGroup)
        {
            InvalidateHittingSetAlgorithmDimensionsCache();
            try
            {
                return await hittingSetRepository.DeleteHittingSetAlgorithmGroupAsync(algorithmGroup);
            }
            finally
            {
                InvalidateHittingSetAlgorithmDimensionsCache();
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task<string?> DeleteHittingSetInputGroupAsync(HittingSetInputGroup inputGroup)
        {
            InvalidateHittingSetAlgorithmDimensionsCache();
            try
            {
                return await hittingSetRepository.DeleteHittingSetInputGroupAsync(inputGroup);
            }
            finally
            {
                InvalidateHittingSetAlgorithmDimensionsCache();
            }
        }

        //----------------------------------------------------------------------------------------------------------------------
        public async Task<List<HittingSetInputDao>> GetHittingSetInputsAsync(HittingSetPerfomanceFilter? hittingSetPerfomanceFilter,
            bool TaskTypeFilter1, bool TaskTypeFilter2, bool TaskTypeFilter4, bool TaskTypeFilter8, bool TaskTypeFilter16, bool TaskTypeFilter32,
            bool showAllTaskTypes,
            bool greedyImproveRDFilter, bool greedyImproveFilter, bool GreedyRelationFilter, bool GreedySimpleFilter,
            bool isomorphicFilter,
            string SelectedInputDataSort)
        {
            int taskTypeFilter = 0;
            if (TaskTypeFilter1)
                taskTypeFilter = taskTypeFilter | 1;
            if (TaskTypeFilter2)
                taskTypeFilter = taskTypeFilter | 2;
            if (TaskTypeFilter4)
                taskTypeFilter = taskTypeFilter | 4;
            if (TaskTypeFilter8)
                taskTypeFilter = taskTypeFilter | 8;
            if (TaskTypeFilter16)
                taskTypeFilter = taskTypeFilter | 16;
            if (TaskTypeFilter32)
                taskTypeFilter = taskTypeFilter | 32;

            int greedyComparisonFilter = 0;
            if (greedyImproveRDFilter)
                greedyComparisonFilter = greedyComparisonFilter | 1;
            if (greedyImproveFilter)
                greedyComparisonFilter = greedyComparisonFilter | 2;
            if (GreedyRelationFilter)
                greedyComparisonFilter = greedyComparisonFilter | 4;
            if (GreedySimpleFilter)
                greedyComparisonFilter = greedyComparisonFilter | 8;


            if (hittingSetPerfomanceFilter != null)
            {
                hittingSetPerfomanceFilter.TaskTypeFilter = taskTypeFilter;
                hittingSetPerfomanceFilter.ApplyTaskTypeFilter = !showAllTaskTypes;
                hittingSetPerfomanceFilter.GreedyComparisonFilter = greedyComparisonFilter;
                hittingSetPerfomanceFilter.IsomorphicFilter = isomorphicFilter;
            }
            List<HittingSetInputDao> items = await hittingSetRepository.GetHittingSetInputsAsync(hittingSetPerfomanceFilter, SelectedInputDataSort);
            return items;
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task ExecuteAlgorithmAsync(List<(string algorithm, string algorithmDetail)> algorithms, int dimension, int numberOfSet, bool isInputForce)
        {
            InvalidateHittingSetAlgorithmDimensionsCache();
            try
            {
                int сardinality = dimension;
                int length = numberOfSet;
                List<IHittingSetAlgorithm> hittingSetAlgorithms = GetAlgorithm(algorithms, dimension);

                if (isInputForce)
                {
                    HittingSetAlgorithmRunner enumeration = new HittingSetAlgorithmRunner(hittingSetAlgorithms, hittingSetRepository, сardinality, length, 1000, 1, 1);
                    await enumeration.ExecuteAsync();
                }
                else
                {
                    List<InputDataSlim> inputDataList = await hittingSetRepository.GetInputDataAsync(dimension, numberOfSet, 0);
                    if (inputDataList.Count > 0)
                    {
                        HittingSetAlgorithmDbRunner enumeration = new HittingSetAlgorithmDbRunner(hittingSetAlgorithms, hittingSetRepository, inputDataList, сardinality, length, 0, 1000, 1, 1);
                        await enumeration.ExecuteAsync();

                    }
                    else
                    {
                        HittingSetAlgorithmRunner enumeration = new HittingSetAlgorithmRunner(hittingSetAlgorithms, hittingSetRepository, сardinality, length, 1000, 1, 1);
                        await enumeration.ExecuteAsync();
                    }
                }
            }
            finally
            {
                InvalidateHittingSetAlgorithmDimensionsCache();
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        public async Task ExecuteAlgorithmStepAsync(List<(string algorithm, string algorithmDetail)> algorithms, string CalculationStep, string CombinationType,
            int dimension, int numberOfSet, long maxCount, bool isInputForce)
        {
            InvalidateHittingSetAlgorithmDimensionsCache();
            try
            {
                int сardinality = dimension;
                int length = numberOfSet;
                List<IHittingSetAlgorithm> hittingSetAlgorithms = GetAlgorithm(algorithms, dimension);

                if (isInputForce)
                {
                    HittingSetAlgorithmStepRunner enumerationStep = new HittingSetAlgorithmStepRunner(hittingSetAlgorithms, hittingSetRepository,
                        CalculationStep, CombinationType, сardinality, length, maxCount, 1000, 1, 1);
                    await enumerationStep.ExecuteAsync();
                }
                else
                {
                    List<InputDataSlim> inputDataList = await hittingSetRepository.GetInputDataAsync(dimension, numberOfSet, maxCount);
                    if (inputDataList.Count > 0)
                    {
                        HittingSetAlgorithmDbRunner enumeration = new HittingSetAlgorithmDbRunner(hittingSetAlgorithms, hittingSetRepository, inputDataList, сardinality, length, maxCount, 1000, 1, 1);
                        await enumeration.ExecuteAsync();
                    }
                    else
                    {
                        HittingSetAlgorithmStepRunner enumerationStep = new HittingSetAlgorithmStepRunner(hittingSetAlgorithms, hittingSetRepository,
                            CalculationStep, CombinationType, сardinality, length, maxCount, 1000, 1, 1);
                        await enumerationStep.ExecuteAsync();
                    }
                }
            }
            finally
            {
                InvalidateHittingSetAlgorithmDimensionsCache();
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        private List<IHittingSetAlgorithm> GetAlgorithm(List<(string algorithm, string algorithmDetail)> algorithms, int dimension)
        {
#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.
            List<IHittingSetAlgorithm> hittingSetAlgorithm = algorithms.Where(a => a.algorithm != "AllGreedy").Select(a =>
            {
                IHittingSetAlgorithm? ac = a switch
                {
                    { algorithm: "BruteForceHittingSetBinaryNumbers", algorithmDetail: _ } => new BruteForceHittingSetBinaryNumbers(),
                    { algorithm: "BruteForceHittingSetBinaryNumbersVer2", algorithmDetail: _ } => new BruteForceHittingSetBinaryNumbersVer2(),
                    { algorithm: "BruteForceHittingSetAsTree", algorithmDetail: _ } => new BruteForceHittingSetAsTree(dimension),
                    { algorithm: "BruteForceHittingSetAsTreeDirect", algorithmDetail: _ } => new BruteForceHittingSetAsTreeDirect(dimension),
                    { algorithm: "HittingSetBranchAndBound", algorithmDetail: _ } => new HittingSetBranchAndBound(dimension),
                    { algorithm: "HittingSetBranchAndBoundByValue", algorithmDetail: _ } => new HittingSetBranchAndBoundByValue(dimension),
                    { algorithm: "HittingSetBranchAndBoundFirst", algorithmDetail: _ } => new HittingSetBranchAndBoundFirst(dimension),
                    { algorithm: "HittingSetGreedySimple", algorithmDetail: _ } => new HittingSetGreedySimple(),
                    { algorithm: "HittingSetGreedyImprove", algorithmDetail: _ } => new HittingSetGreedyImprove(),
                    { algorithm: "HittingSetGreedyRelation", algorithmDetail: _ } => new HittingSetGreedyRelation(),
                    { algorithm: "HittingSetGreedyImproveRD", algorithmDetail: _ } => new HittingSetGreedyImproveRD(),
                    { algorithm: "HittingSetTriangleBranchAndBound", algorithmDetail: _ } => new HittingSetTriangleBranchAndBound(dimension),
                    { algorithm: "HittingSetTriangle", algorithmDetail: _ } => new HittingSetTriangle(dimension),
                    { algorithm: "Empty", algorithmDetail: _ } => new EmptyHSAlgorithm(dimension),
                    { algorithm: "HittingSetTriangleStrategy", algorithmDetail: "SelectElementSimpleStrategy" } => new HittingSetTriangleStrategy(dimension, new SelectElementSimpleStrategy()),
                    { algorithm: "HittingSetTriangleStrategy", algorithmDetail: "SelectElementRelationStrategy" } => new HittingSetTriangleStrategy(dimension, new SelectElementRelationStrategy()),
                    { algorithm: "HittingSetTriangleStrategy", algorithmDetail: "SelectElementImproveStrategy" } => new HittingSetTriangleStrategy(dimension, new SelectElementImproveStrategy()),
                    { algorithm: "HittingSetTriangleStrategy", algorithmDetail: "SelectElementImproveRDStrategy" } => new HittingSetTriangleStrategy(dimension, new SelectElementImproveRDStrategy()),
                    _ => null
                };
                return ac;
            }).ToList();
#pragma warning restore CS8619 // Nullability of reference types in value doesn't match target type.
            if (algorithms.Any(a => a.algorithm == "AllGreedy"))
            {
                hittingSetAlgorithm.Add(new HittingSetGreedySimple());
                hittingSetAlgorithm.Add(new HittingSetGreedyImprove());
                hittingSetAlgorithm.Add(new HittingSetGreedyRelation());
                hittingSetAlgorithm.Add(new HittingSetGreedyImproveRD());
            }
            return hittingSetAlgorithm;
        }
        //----------------------------------------------------------------------------------------------------------------------
    }
    //----------------------------------------------------------------------------------------------------------------------
}
