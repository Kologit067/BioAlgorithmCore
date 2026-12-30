using System.Threading.Tasks;
using BioAlgorithm.Data.Contract.Enums;
using BioAlgorithm.Data.Contract.HittingSet.Data.Contract;
using HittingSet.Data.Contract;

namespace BioAlgorithm.Services.Contract
{
    public interface IHittingSetService
    {
        Task<List<HittingSetAlgorithmGroup>> GetAlgorithmsAsync();
        Task<IEnumerable<HittingSetAlgorithWithDimension>> GetHittingSetAlgorithmWithDimensionsAsync();
        void InvalidateHittingSetAlgorithmDimensionsCache();
        Task<List<HittingSetAlgorithmGroupDimension>> GetHittingSetAlgorithmGroupDimensionsAsync(string order);
        Task<List<HittingSetInputGroup>> GetHittingSetInputGroupsAsync(string order);
        Task<List<HittingSetPerfomance>> GetHittingSetPerformanceListAsync(HittingSetPerfomanceFilter hittingSetPerfomanceFilter, string order);
        Task<List<InputDataGreedyComparison>> GetInputDataGreedyComparisonsAsync(HittingSetPerfomanceFilter? hittingSetPerfomanceFilter,
            bool taskTypeFilter1, bool taskTypeFilter2, bool taskTypeFilter4, bool taskTypeFilter8, bool taskTypeFilter16, bool taskTypeFilter32,
            bool showAllTaskTypes,
            bool greedyImproveRDFilter, bool greedyImproveFilter, bool greedyRelationFilter, bool greedySimpleFilter,
            string order);
        Task<List<HittingSetPerfomanceCompare>> GetHittingSetPerformanceCompareListAsync(HittingSetPerfomanceCompareFilter hittingSetPerfomanceCompareFilter);
        Task<string?> DeleteHittingSetAlgorithmAsync(HittingSetAlgorithmGroup algorithm);
        Task<string?> DeleteHittingSetAlgorithmGroupAsync(HittingSetAlgorithmGroupDimension algorithmGroup);
        Task<string?> DeleteHittingSetInputGroupAsync(HittingSetInputGroup inputGroup);
        Task<string> TestIsomorphismAsync(string algorithmName, int dimension, int numberOfSet, long step, bool isBipart = false);
        Task<string> DefineTaskTypeAsync(string algorithmName, int dimension, int numberOfSet, long step);
        Task<string> DefineGreedyComparisonAsync(string algorithmName, int dimension, int numberOfSet, long maxCount);
        Task ExecuteAlgorithmAsync(List<(string algorithm, string algorithmDetail)> algorithms, int dimension, int numberOfSet, bool isInputForce);
        Task ExecuteAlgorithmStepAsync(List<(string algorithm, string algorithmDetail)> algorithms, string CalculationStep, string CombinationType,
            int dimension, int numberOfSet, long maxCount, bool isInputForce);
        Task<List<HittingSetInputDao>> GetHittingSetInputsAsync(HittingSetPerfomanceFilter? hittingSetPerfomanceFilter,
            bool TaskTypeFilter1, bool TaskTypeFilter2, bool TaskTypeFilter4, bool TaskTypeFilter8, bool TaskTypeFilter16, bool TaskTypeFilter32,
            bool showAllTaskTypes,
            bool greedyImproveRDFilter, bool greedyImproveFilter, bool GreedyRelationFilter, bool GreedySimpleFilter,
            bool isomorphicFilter,
            string SelectedInputDataSort);
        Task<string> ExecuteTaskAsync(KindOfInputTaskEnum kindOfInputTask, int? dimension, int? numberOfSet, long? maxCount);
    }
}
