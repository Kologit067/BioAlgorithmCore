using System.Numerics;

namespace BioAlgorithm.Services.Contract
{
    public interface IHittingSetAlgorithmStepRunner
    {
        BigInteger MaxCount { get; }
        BigInteger Step { get; }
        Task<bool> ExecuteAsync();
    }
}
