using System.Windows;
using BioAlgorithmViewModel.HittingSet;
using BioAlgorithmViewModel.HittingSet.Messages;
using BioAlgorithm.Services.Contract;

namespace BioAlgorithm.Core.HittingSet
{
    /// <summary>
    /// Interaction logic for PrepareAndExecuteWindow.xaml
    /// </summary>
    public partial class PrepareAndExecuteWindow : Window
    {
        private readonly StartTaskMessage _message;
        private readonly IHittingSetService hittingSetService;
        public PrepareAndExecuteWindow(StartTaskMessage message, IHittingSetService hittingSetService)
        {
            InitializeComponent();
            _message = message;
            this.hittingSetService = hittingSetService;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = new PrepareAndExecuteViewModel(_message, hittingSetService);
        }
    }
}
