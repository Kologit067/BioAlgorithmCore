

using BioAlgorithm.Data.Contract.Enums;

namespace BioAlgorithmViewModel.HittingSet.Messages
{
    public class StartInputTaskMessage
    {
        public int? NumberOfSet { get; set; }
        public int? Dimension { get; set; }
        public long? Step { get; set; }
        public long? MaxCount { get; set; }
        public KindOfInputTaskEnum KindOfInputTask { get; set; }
    }
}
