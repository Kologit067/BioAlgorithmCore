using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BioAlgorithmViewModel.HittingSet.Messages;
using BioAlgorithmViewModel.HittingSet;
using BioAlgorithm.Services.Contract;

namespace BioAlgorithm.Core.HittingSet
{
    /// <summary>
    /// Interaction logic for ExecuteInputTaskWindow.xaml
    /// </summary>
    public partial class ExecuteInputTaskWindow : Window
    {
        private readonly StartInputTaskMessage _message;
        private readonly IHittingSetService hittingSetService;
        public ExecuteInputTaskWindow(StartInputTaskMessage message, IHittingSetService hittingSetService)
        {
            InitializeComponent();
            _message = message;
            this.hittingSetService = hittingSetService;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = new ExecuteInputTaskViewModel(_message, hittingSetService);
        }

    }
}
