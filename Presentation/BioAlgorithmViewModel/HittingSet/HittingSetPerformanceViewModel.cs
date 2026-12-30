using BioAlgorithmViewModel.Common;
using BioAlgorithmViewModel.Mappings;
using BioAlgorithmViewModel.HittingSet.Messages;
using BioAlgorithmViewModel.HittingSet.Utility;
using BioAlgorithm.Services.Contract;
using HittingSet.Data.Contract;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace BioAlgorithmViewModel.HittingSet
{
    public class HittingSetPerformanceViewModel : HittingSetBaseViewModel
    {
        public ObservableCollection<int> NumberOfSetItems { get; } = new();
        public ObservableCollection<int> DimensionItems { get; } = new();
        public ObservableCollection<long> MaxCountItems { get; } = new();
        public ObservableCollection<long> StepItems { get; } = new();
        public ObservableCollection<string> AlgorithmItems { get; } = new();

        private List<HittingSetAlgorithWithDimension> _filterItems = new();
        private bool _updatingFilterItems;
        private bool _filterItemsLoaded;

        private async Task LoadFilterItemsAsync()
        {
            try
            {
                _filterItems = (await hittingSetService.GetHittingSetAlgorithmWithDimensionsAsync()).ToList();
                _filterItemsLoaded = true;
                UpdateFilterItems(0, HittingSetPerfomanceFilter.NumberOfSet.HasValue);
            }
            catch (Exception exception)
            {
                ExecutionState = $"Failed to load filter values: {exception.Message}";
            }
        }

        private void FilterPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (_updatingFilterItems || !_filterItemsLoaded)
            {
                return;
            }

            int start = e.PropertyName switch
            {
                nameof(HittingSetFilterViewModel.NumberOfSet) => 1,
                nameof(HittingSetFilterViewModel.Dimension) => 2,
                nameof(HittingSetFilterViewModel.MaxCount) => 3,
                nameof(HittingSetFilterViewModel.Step) => 4,
                _ => -1
            };
            if (start >= 0)
            {
                UpdateFilterItems(start);
            }
        }

        private void UpdateFilterItems(int start, bool preserveSelection = false)
        {
            _updatingFilterItems = true;
            try
            {
                HittingSetFilterViewModel filter = HittingSetPerfomanceFilter;
                if (start <= 0)
                {
                    int? selected = filter.NumberOfSet;
                    ReplaceItems(NumberOfSetItems, _filterItems.Select(item => item.NumberOfSet));
                    filter.NumberOfSet = preserveSelection && selected.HasValue && NumberOfSetItems.Contains(selected.Value)
                        ? selected : NumberOfSetItems.Count > 0 ? NumberOfSetItems[0] : null;
                }
                if (start <= 1)
                {
                    int? selected = filter.Dimension;
                    ReplaceItems(DimensionItems, _filterItems.Where(item => item.NumberOfSet == filter.NumberOfSet).Select(item => item.Dimension));
                    filter.Dimension = preserveSelection && selected.HasValue && DimensionItems.Contains(selected.Value)
                        ? selected : DimensionItems.Count > 0 ? DimensionItems[0] : null;
                }
                if (start <= 2)
                {
                    long? selected = filter.MaxCount;
                    ReplaceItems(MaxCountItems, _filterItems.Where(item => item.NumberOfSet == filter.NumberOfSet && item.Dimension == filter.Dimension).Select(item => item.MaxCount));
                    filter.MaxCount = preserveSelection && selected.HasValue && MaxCountItems.Contains(selected.Value)
                        ? selected : MaxCountItems.Count > 0 ? MaxCountItems[0] : null;
                }
                if (start <= 3)
                {
                    long? selected = filter.Step;
                    ReplaceItems(StepItems, _filterItems.Where(item => item.NumberOfSet == filter.NumberOfSet && item.Dimension == filter.Dimension && item.MaxCount == filter.MaxCount).Select(item => item.Step));
                    filter.Step = preserveSelection && selected.HasValue && StepItems.Contains(selected.Value)
                        ? selected : StepItems.Count > 0 ? StepItems[0] : null;
                }
                if (start <= 4)
                {
                    string selected = filter.Algorithm;
                    ReplaceItems(AlgorithmItems, _filterItems.Where(item => item.NumberOfSet == filter.NumberOfSet && item.Dimension == filter.Dimension && item.MaxCount == filter.MaxCount && item.Step == filter.Step).Select(item => item.Algorithm));
                    filter.Algorithm = preserveSelection && AlgorithmItems.Contains(selected)
                        ? selected : AlgorithmItems.FirstOrDefault();
                }
            }
            finally
            {
                _updatingFilterItems = false;
            }
        }

        private static void ReplaceItems<T>(ObservableCollection<T> target, IEnumerable<T> values)
        {
            List<T> sortedValues = values.Distinct().OrderBy(value => value).ToList();
            target.Clear();
            foreach (T value in sortedValues)
            {
                target.Add(value);
            }
        }

        //----------------------------------------------------------------------------------------------------------------------
        private ObservableCollection<HittingSetPerfomance> hittingSetPerformanceList;
        public ObservableCollection<HittingSetPerfomance> HittingSetPerformanceList
        {
            get
            {
                return hittingSetPerformanceList;
            }
            set
            {
                hittingSetPerformanceList = value;
                OnPropertyChanged(nameof(HittingSetPerformanceList));
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        private HittingSetPerfomance selectedHittingSetItem;
        public HittingSetPerfomance SelectedHittingSetItem
        {
            get
            {
                return selectedHittingSetItem;
            }
            set
            {
                selectedHittingSetItem = value;
                OnPropertyChanged(nameof(SelectedHittingSetItem));
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        private string selectedHittingSetPerformanceSort;
        public string SelectedHittingSetPerformanceSort
        {
            get
            {
                return selectedHittingSetPerformanceSort;
            }
            set
            {
                selectedHittingSetPerformanceSort = value;
                OnPropertyChanged(nameof(SelectedHittingSetPerformanceSort));
            }
        }

        //----------------------------------------------------------------------------------------------------------------------
        private List<string> hittingSetPerformanceSortItems;
        public List<string> HittingSetPerformanceSortItems
        {
            get
            {
                return hittingSetPerformanceSortItems;
            }
            set
            {
                hittingSetPerformanceSortItems = value;
                OnPropertyChanged(nameof(HittingSetPerformanceSortItems));
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        private HittingSetFilterViewModel hittingSetPerfomanceFilter;
        public HittingSetFilterViewModel HittingSetPerfomanceFilter
        {
            get
            {
                return hittingSetPerfomanceFilter;
            }
            set
            {
                hittingSetPerfomanceFilter = value;
                OnPropertyChanged(nameof(HittingSetPerfomanceFilter));
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        public HittingSetPerformanceViewModel(IHittingSetService hittingSetService) : base(hittingSetService)
        {
            HittingSetPerformanceList = new ObservableCollection<HittingSetPerfomance>();
            HittingSetPerformanceSortItems = new List<string>()
            {
                "Algorithm, Dimension, NumberOfSet, Step, InputDataShort",
                "Algorithm, Dimension, NumberOfSet, Step, HittingSetPerfomanceId",
                "Algorithm, NumberOfSet, Dimension, Step, InputDataShort",
                "Algorithm, NumberOfSet, Dimension, Step, HittingSetPerfomanceId",
                "Dimension, NumberOfSet, Algorithm, Step, InputDataShort",
                "Dimension, NumberOfSet, Algorithm, Step, HittingSetPerfomanceId",
                "NumberOfSet, Dimension, Algorithm, Step, InputDataShort",
                "NumberOfSet, Dimension, Algorithm, Step, HittingSetPerfomanceId"
            };
            SelectedHittingSetPerformanceSort = HittingSetPerformanceSortItems[0];
            HittingSetPerfomanceFilter = new HittingSetFilterViewModel();
            HittingSetPerfomanceFilter.PropertyChanged += FilterPropertyChanged;
            Messenger.Default.Register<AlgorithmToFilterMessage>(this, OnAlgorithmToFilterMessageReceived, typeof(AlgorithmToFilterMessage));
            Messenger.Default.Register<AlgorithmGroupToFilterMessage>(this, OnAlgorithmGroupToFilterMessageReceived, typeof(AlgorithmGroupToFilterMessage));
            HittingSetPerfomanceFilter.PageSize = 1000;
            HittingSetPerfomanceFilter.PageNumber = 1;
            _ = LoadFilterItemsAsync();
        }
        //----------------------------------------------------------------------------------------------------------------------
        public HittingSetPerformanceViewModel(IHittingSetService hittingSetService, AlgorithmGroupOpenWindowMessage message)
            : this(hittingSetService)
        {

            _updatingFilterItems = true;
            HittingSetPerfomanceFilter.Algorithm = message.Algorithm;
            HittingSetPerfomanceFilter.Dimension = message.Dimension;
            HittingSetPerfomanceFilter.NumberOfSet = message.NumberOfSet;
            HittingSetPerfomanceFilter.Step = message.Step;
            HittingSetPerfomanceFilter.MaxCount = message.MaxCount;
            _updatingFilterItems = false;
            if (_filterItemsLoaded)
            {
                UpdateFilterItems(0, true);
            }
        }
        private bool refreshHittingSetAlgorithmGroupEnable = true;
        //----------------------------------------------------------------------------------------------------------------------
        private ICommand refreshHittingSetPerformanceListCommand;
        public ICommand RefreshHittingSetPerformanceListCommand
        {
            get
            {
                if (refreshHittingSetPerformanceListCommand == null)
                {
                    refreshHittingSetPerformanceListCommand = new DelegateCommand(RefreshHittingSetPerformanceListAction, CanRefreshHittingSetPerformanceListAction);
                }
                return refreshHittingSetPerformanceListCommand;
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        private async void RefreshHittingSetPerformanceListAction()
        {
            ExecutionState = "Query running...";
            refreshHittingSetAlgorithmGroupEnable = false;

            HittingSetPerformanceList.Clear();
            HittingSetPerfomanceFilter? hittingSetPerfomanceFilterDto = HittingSetPerfomanceFilter.Map();
            List<HittingSetPerfomance> items = await hittingSetService.GetHittingSetPerformanceListAsync(hittingSetPerfomanceFilterDto, SelectedHittingSetPerformanceSort);
            foreach (HittingSetPerfomance item in items)
                HittingSetPerformanceList.Add(item);
            TotalNumberRows = items.FirstOrDefault()?.TotalNumberRows ?? 0;
            NumberRowsOnPage = items.Count;

            ExecutionState = "Query completed.";
            refreshHittingSetAlgorithmGroupEnable = true;
        }
        //----------------------------------------------------------------------------------------------------------------------
        private bool CanRefreshHittingSetPerformanceListAction()
        {
            return refreshHittingSetAlgorithmGroupEnable;
        }
        ////----------------------------------------------------------------------------------------------------------------------
        //private ICommand makeGraphCommand;
        //public ICommand MakeGraphCommand
        //{
        //    get
        //    {
        //        if (makeGraphCommand == null)
        //        {
        //            makeGraphCommand = new DelegateCommand(MakeGraphAction, CanMakeGraphAction);
        //        }
        //        return makeGraphCommand;
        //    }
        //}
        ////----------------------------------------------------------------------------------------------------------------------
        //private void MakeGraphAction()
        //{
        //    Messenger.Default.Send<HittingSetTabChangeMessage>(new HittingSetTabChangeMessage()
        //    {
        //        HittingSetTabName = "BipartiteGraph"
        //    }, typeof(HittingSetTabChangeMessage));
        //    Messenger.Default.Send<InputDataToGraphMessage>(new InputDataToGraphMessage()
        //    {
        //        InputData = SelectedHittingSetItem.InputData
        //    }, typeof(InputDataToGraphMessage));
        //}
        ////----------------------------------------------------------------------------------------------------------------------
        //private bool CanMakeGraphAction()
        //{
        //    return true;
        //}
        protected override string GetGraphData()
        {
            return SelectedHittingSetItem.InputData;
        }
        //----------------------------------------------------------------------------------------------------------------------
        private void OnAlgorithmToFilterMessageReceived(AlgorithmToFilterMessage algorithmToFilterMessage)
        {
            _updatingFilterItems = true;
            HittingSetPerfomanceFilter.Algorithm = algorithmToFilterMessage.Algorithm;
            HittingSetPerfomanceFilter.Dimension = null;
            HittingSetPerfomanceFilter.NumberOfSet = null;
            HittingSetPerfomanceFilter.Step = null;
            HittingSetPerfomanceFilter.MaxCount = null;
            _updatingFilterItems = false;
            RefreshHittingSetPerformanceListAction();
        }
        //----------------------------------------------------------------------------------------------------------------------
        private void OnAlgorithmGroupToFilterMessageReceived(AlgorithmGroupToFilterMessage algorithmGroupToFilterMessage)
        {
            _updatingFilterItems = true;
            HittingSetPerfomanceFilter.Algorithm = algorithmGroupToFilterMessage.Algorithm;
            HittingSetPerfomanceFilter.Dimension = algorithmGroupToFilterMessage.Dimension;
            HittingSetPerfomanceFilter.NumberOfSet = algorithmGroupToFilterMessage.NumberOfSet;
            HittingSetPerfomanceFilter.Step = algorithmGroupToFilterMessage.Step;
            HittingSetPerfomanceFilter.MaxCount = algorithmGroupToFilterMessage.MaxCount;
            _updatingFilterItems = false;
            if (_filterItemsLoaded)
            {
                UpdateFilterItems(0, true);
            }
            RefreshHittingSetPerformanceListAction();
        }
        //----------------------------------------------------------------------------------------------------------------------
    }
    //----------------------------------------------------------------------------------------------------------------------
}
