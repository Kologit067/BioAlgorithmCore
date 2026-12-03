using BioAlgorithmViewModel.Common;
using BioAlgorithmViewModel.HittingSet;
using BioAlgorithm.Services.Contract;

namespace BioAlgorithmViewModel
{
    //----------------------------------------------------------------------------------------------------------------------
    // class AlgorithmViewModel
    //----------------------------------------------------------------------------------------------------------------------
    public class AlgorithmViewModel : ViewModelBase
    {
        private HittingSetViewModel hittingSets;
        public HittingSetViewModel HittingSets
        {
            get
            {
                return hittingSets;
            }
            set
            {
                hittingSets = value;
                OnPropertyChanged(nameof(HittingSets));
            }
        }
        public AlgorithmViewModel(IHittingSetService hittingSetService)
        {
            HittingSets = new HittingSetViewModel(hittingSetService);
        }

    }
}
