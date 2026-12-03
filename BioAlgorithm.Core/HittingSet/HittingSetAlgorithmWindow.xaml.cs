using System.Windows;
using BioAlgorithm.Services.Contract;
using BioAlgorithmViewModel.HittingSet;
using BioAlgorithmViewModel.HittingSet.Messages;

namespace BioAlgorithm.Core.HittingSet
{
    /// <summary>
    /// Interaction logic for HittingSetAlgorithmWindow.xaml
    /// </summary>
    public partial class HittingSetAlgorithmWindow : Window
    {
        private readonly HittingSetPerformanceViewModel viewModel;
        public HittingSetAlgorithmWindow(AlgorithmGroupOpenWindowMessage message, IHittingSetService hittingSetService)
        {
            InitializeComponent();
            viewModel = new HittingSetPerformanceViewModel(hittingSetService);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = viewModel;
        }
    }
}
