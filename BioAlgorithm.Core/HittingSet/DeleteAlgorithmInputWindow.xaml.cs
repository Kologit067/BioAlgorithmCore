using System.Windows;
using BioAlgorithmViewModel.HittingSet;
using BioAlgorithmViewModel.HittingSet.Messages;
using BioAlgorithm.Services.Contract;

namespace BioAlgorithm.Core.HittingSet
{
    /// <summary>
    /// Interaction logic for DeleteAlgorithmInputWindow.xaml
    /// </summary>
    public partial class DeleteAlgorithmInputWindow : Window
    {
        private readonly DeleteAlgorithmInputMessage _message;
        private readonly IHittingSetService hittingSetService;
        public DeleteAlgorithmInputWindow(DeleteAlgorithmInputMessage message, IHittingSetService hittingSetService)
        {
            InitializeComponent();
            _message = message;
            this.hittingSetService = hittingSetService;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DeleteAlgorithmInputViewModel context = new DeleteAlgorithmInputViewModel(_message, hittingSetService);
            context.CloseAction += () =>
            {
                Close();
            };
            DataContext = context;
        }
    }
}
