using System.Windows;
using BioAlgorithmViewModel.HittingSet;
using BioAlgorithmViewModel.HittingSet.Messages;
using BioAlgorithm.Services.Contract;

namespace BioAlgorithm.Core.HittingSet
{
    /// <summary>
    /// Interaction logic for PrepareAndExecuteStepWindow.xaml
    /// </summary>
    public partial class PrepareAndExecuteStepWindow : Window
    {
        private readonly StartTaskStepMessage _message;
        private readonly IHittingSetService hittingSetService;
        public PrepareAndExecuteStepWindow(StartTaskStepMessage message, IHittingSetService hittingSetService)
        {
            InitializeComponent();
            _message = message;
            this.hittingSetService = hittingSetService;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = new PrepareAndExecuteStepViewModel(_message, hittingSetService);
        }
    }
}
