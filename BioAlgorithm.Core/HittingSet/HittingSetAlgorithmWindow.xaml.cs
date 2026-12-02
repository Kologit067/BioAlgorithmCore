using System.Windows;
using BioAlgorithm.Data.HittingSet.Data;
using BioAlgorithm.Services.Contract;
using BioAlgorithm.Services.HittingSet;
using BioAlgorithmViewModel.HittingSet;
using BioAlgorithmViewModel.HittingSet.Messages;

namespace BioAlgorithm.Core.HittingSet
{
    /// <summary>
    /// Interaction logic for HittingSetAlgorithmWindow.xaml
    /// </summary>
    public partial class HittingSetAlgorithmWindow : Window
    {
        private HittingSetPerformanceViewModel? viewModel;
        private AlgorithmGroupOpenWindowMessage message;
        public HittingSetAlgorithmWindow(AlgorithmGroupOpenWindowMessage message)
        {
            InitializeComponent();
            this.message  = message;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            IHittingSetService hittingSetService = new HittingSetService();
            viewModel = new HittingSetPerformanceViewModel(hittingSetService);
            DataContext = viewModel;
        }
    }
}
