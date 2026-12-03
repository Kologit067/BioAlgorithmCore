using System.Windows.Input;
using BioAlgorithm.Data.Contract.Enums;
using BioAlgorithm.Services.Contract;
using BioAlgorithm.Services.HittingSet;
using BioAlgorithmViewModel.Common;
using BioAlgorithmViewModel.HittingSet.Messages;

namespace BioAlgorithmViewModel.HittingSet
{
    //----------------------------------------------------------------------------------------------------------------------
    // class PrepareAndExecuteViewModel
    //----------------------------------------------------------------------------------------------------------------------
    public class ExecuteInputTaskViewModel : CaseDefinitionViewModel
    {
        private readonly IHittingSetService hittingSetService;
        private readonly KindOfInputTaskEnum KindOfInputTask;
        private string title;
        public string Title
        {
            get
            {
                return title;
            }
            set
            {
                title = value;
                OnPropertyChanged(nameof(Title));
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        public ExecuteInputTaskViewModel(StartInputTaskMessage message)
        {
            KindOfInputTask = message.KindOfInputTask;
            if (message.NumberOfSet != null)
            {
                NumberOfSet = message.NumberOfSet;
            }
            if (message.Dimension != null)
            {
                Dimension = message.Dimension;
            }
            //if (message.Step != null)
            //{
            //    Step = message.Step;
            //}
            if (message.MaxCount != null)
            {
                MaxCount = message.MaxCount;
            }
            else
            {
                MaxCount = 0;
            }
            hittingSetService = new HittingSetService();

            Title = message.KindOfInputTask switch
            {
                KindOfInputTaskEnum.Isomorphism => "Define Isomorphism of Graph",
                KindOfInputTaskEnum.IsomorphismByPart => "Define Isomorphism of Bipartite Graph",
                KindOfInputTaskEnum.DefineTypeTask => "Define Type of Task",
                KindOfInputTaskEnum.DefineGreedyComparison => "Define GreedyComparison",
            };
        }

 
        private bool ExecuteTaskEnable = true;
        //----------------------------------------------------------------------------------------------------------------------
        private ICommand executeTaskCommand;
        public ICommand ExecuteTaskCommand
        {
            get
            {
                if (executeTaskCommand == null)
                {
                    executeTaskCommand = new DelegateCommand(ExecuteTaskAction, CanTaskAlgorithmAction);
                }
                return executeTaskCommand;
            }
        }
        //----------------------------------------------------------------------------------------------------------------------
        private async void ExecuteTaskAction()
        {
            ExecutionState = "Task running...";
            ExecuteTaskEnable = false;

            if (Dimension.HasValue && NumberOfSet.HasValue)
            {
                executionState = await hittingSetService.ExecuteTaskAsync(KindOfInputTask, Dimension, NumberOfSet, MaxCount);
            }

            ExecuteTaskEnable = true;
        }
        //----------------------------------------------------------------------------------------------------------------------
        private bool CanTaskAlgorithmAction()
        {
            return ExecuteTaskEnable && Dimension.HasValue && NumberOfSet.HasValue;
        }
        //----------------------------------------------------------------------------------------------------------------------

    }
}
