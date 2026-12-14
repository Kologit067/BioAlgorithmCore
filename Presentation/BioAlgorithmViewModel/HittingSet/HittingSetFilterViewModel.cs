namespace BioAlgorithmViewModel.HittingSet
{
    public class HittingSetFilterViewModel : CaseDefinitionViewModel
    {
        private int? top;
        public int? Top
        {
            get
            {
                return top;
            }
            set
            {
                top = value;
                OnPropertyChanged(nameof(Top));
            }
        }
        private int? pageSize;
        public int? PageSize
        {
            get
            {
                return pageSize;
            }
            set
            {
                pageSize = value;
                OnPropertyChanged(nameof(PageSize));
            }
        }
        private int? pageNumber;
        public int? PageNumber
        {
            get
            {
                return pageNumber;
            }
            set
            {
                pageNumber = value;
                OnPropertyChanged(nameof(PageNumber));
            }
        }
        private string inputLen;
        public string InputLen
        {
            get
            {
                return inputLen;
            }
            set
            {
                inputLen = value;
                OnPropertyChanged(nameof(InputLen));
            }
        }
        private string inputLenSort;
        public string InputLenSort
        {
            get
            {
                return inputLenSort;
            }
            set
            {
                inputLenSort = value;
                OnPropertyChanged(nameof(InputLenSort));
            }
        }
        private long? numberOfIterationFrom;
        public long? NumberOfIterationFrom
        {
            get
            {
                return numberOfIterationFrom;
            }
            set
            {
                numberOfIterationFrom = value;
                OnPropertyChanged(nameof(NumberOfIterationFrom));
            }
        }
        private long? numberOfIterationTo;
        public long? NumberOfIterationTo
        {
            get
            {
                return numberOfIterationTo;
            }
            set
            {
                numberOfIterationTo = value;
                OnPropertyChanged(nameof(NumberOfIterationTo));
            }
        }
        private long? durationFrom;
        public long? DurationFrom
        {
            get
            {
                return durationFrom;
            }
            set
            {
                durationFrom = value;
                OnPropertyChanged(nameof(DurationFrom));
            }
        }
        private long? durationTo;
        public long? DurationTo
        {
            get
            {
                return durationTo;
            }
            set
            {
                durationTo = value;
                OnPropertyChanged(nameof(DurationTo));
            }
        }
        private bool? isComplete;
        public bool? IsComplete
        {
            get
            {
                return isComplete;
            }
            set
            {
                isComplete = value;
                OnPropertyChanged(nameof(IsComplete));
            }
        }

        private int? countTerminalFrom;
        public int? CountTerminalFrom
        {
            get
            {
                return countTerminalFrom;
            }
            set
            {
                countTerminalFrom = value;
                OnPropertyChanged(nameof(CountTerminalFrom));
            }
        }
        private int? countTerminalTo;
        public int? CountTerminalTo
        {
            get
            {
                return countTerminalTo;
            }
            set
            {
                countTerminalTo = value;
                OnPropertyChanged(nameof(CountTerminalTo));
            }
        }
        private int? bestValue;
        public int? BestValue
        {
            get
            {
                return bestValue;
            }
            set
            {
                bestValue = value;
                OnPropertyChanged(nameof(BestValue));
            }
        }
        private string taskTypeFilterType;
        public string TaskTypeFilterType
        {
            get
            {
                return taskTypeFilterType;
            }
            set
            {
                taskTypeFilterType = value;
                OnPropertyChanged(nameof(TaskTypeFilterType));
            }
        }
        private string greedyComparisonFilterType;
        public string GreedyComparisonFilterType
        {
            get
            {
                return greedyComparisonFilterType;
            }
            set
            {
                greedyComparisonFilterType = value;
                OnPropertyChanged(nameof(GreedyComparisonFilterType));
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        private string pairComparison;
        public string PairComparison
        {
            get
            {
                return pairComparison;
            }
            set
            {
                pairComparison = value;
                OnPropertyChanged(nameof(PairComparison));
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        private string selectedGreedy;
        public string SelectedGreedy
        {
            get
            {
                return selectedGreedy;
            }
            set
            {
                selectedGreedy = value;
                OnPropertyChanged(nameof(SelectedGreedy));
            }
        }

        public HittingSetFilterViewModel()
        {

        }
    }
}
