using System.Reflection;
using BioAlgorithm.Data.Contract.HittingSet.Data.Contract.Interfaces;
using BioAlgorithm.Services.HittingSet;
using HittingSet.Data.Contract;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BioAlgorithm.Core.Test;

[TestClass]
public class HittingSetServiceCacheTests
{
    [TestMethod]
    public async Task ConcurrentCallsShareOneRequestAndReturnIndependentData()
    {
        // arrange.
        IHittingSetRepository repository = DispatchProxy.Create<IHittingSetRepository, RepositoryProxy>();
        RepositoryProxy proxy = (RepositoryProxy)repository;
        var source = new TaskCompletionSource<IEnumerable<HittingSetAlgorithWithDimension>>(TaskCreationOptions.RunContinuationsAsynchronously);
        proxy.Load = () => source.Task;
        var service = new HittingSetService(repository);

        // act.
        Task<IEnumerable<HittingSetAlgorithWithDimension>> first = service.GetHittingSetAlgorithmWithDimensionsAsync();
        Task<IEnumerable<HittingSetAlgorithWithDimension>> second = service.GetHittingSetAlgorithmWithDimensionsAsync();
        int callsBeforeCompletion = proxy.Calls;
        source.SetResult([new HittingSetAlgorithWithDimension { Algorithm = "A", Dimension = 2 }]);
        HittingSetAlgorithWithDimension firstItem = (await first).Single();
        HittingSetAlgorithWithDimension secondItem = (await second).Single();
        firstItem.Dimension = 99;
        HittingSetAlgorithWithDimension cachedItem = (await service.GetHittingSetAlgorithmWithDimensionsAsync()).Single();

        // assert.
        Assert.AreEqual(1, callsBeforeCompletion);
        Assert.AreEqual(2, secondItem.Dimension);
        Assert.AreEqual(2, cachedItem.Dimension);
        Assert.AreEqual(1, proxy.Calls);
    }

    [TestMethod]
    public async Task FailedRequestCanBeRetried()
    {
        // arrange.
        IHittingSetRepository repository = DispatchProxy.Create<IHittingSetRepository, RepositoryProxy>();
        RepositoryProxy proxy = (RepositoryProxy)repository;
        proxy.Load = () => Task.FromException<IEnumerable<HittingSetAlgorithWithDimension>>(new InvalidOperationException());
        var service = new HittingSetService(repository);

        // act.
        Exception? failure = null;
        try
        {
            await service.GetHittingSetAlgorithmWithDimensionsAsync();
        }
        catch (InvalidOperationException exception)
        {
            failure = exception;
        }
        proxy.Load = () => Task.FromResult<IEnumerable<HittingSetAlgorithWithDimension>>([]);
        await service.GetHittingSetAlgorithmWithDimensionsAsync();

        // assert.
        Assert.IsInstanceOfType<InvalidOperationException>(failure);
        Assert.AreEqual(2, proxy.Calls);
    }

    [TestMethod]
    public async Task InvalidatingAnInFlightRequestDoesNotRestoreStaleData()
    {
        // arrange.
        IHittingSetRepository repository = DispatchProxy.Create<IHittingSetRepository, RepositoryProxy>();
        RepositoryProxy proxy = (RepositoryProxy)repository;
        var source = new TaskCompletionSource<IEnumerable<HittingSetAlgorithWithDimension>>(TaskCreationOptions.RunContinuationsAsynchronously);
        proxy.Load = () => source.Task;
        var service = new HittingSetService(repository);

        // act.
        Task<IEnumerable<HittingSetAlgorithWithDimension>> oldRequest = service.GetHittingSetAlgorithmWithDimensionsAsync();
        service.InvalidateHittingSetAlgorithmDimensionsCache();
        proxy.Load = () => Task.FromResult<IEnumerable<HittingSetAlgorithWithDimension>>([new HittingSetAlgorithWithDimension { Algorithm = "new" }]);
        await service.GetHittingSetAlgorithmWithDimensionsAsync();
        source.SetResult([new HittingSetAlgorithWithDimension { Algorithm = "old" }]);
        await oldRequest;
        HittingSetAlgorithWithDimension cachedItem = (await service.GetHittingSetAlgorithmWithDimensionsAsync()).Single();

        // assert.
        Assert.AreEqual("new", cachedItem.Algorithm);
        Assert.AreEqual(2, proxy.Calls);
    }

    [TestMethod]
    public async Task DeleteInvalidatesCache()
    {
        // arrange.
        IHittingSetRepository repository = DispatchProxy.Create<IHittingSetRepository, RepositoryProxy>();
        RepositoryProxy proxy = (RepositoryProxy)repository;
        proxy.Load = () => Task.FromResult<IEnumerable<HittingSetAlgorithWithDimension>>([]);
        var service = new HittingSetService(repository);
        await service.GetHittingSetAlgorithmWithDimensionsAsync();

        // act.
        await service.DeleteHittingSetAlgorithmAsync(new HittingSetAlgorithmGroup());
        await service.GetHittingSetAlgorithmWithDimensionsAsync();

        // assert.
        Assert.AreEqual(2, proxy.Calls);
    }

    public class RepositoryProxy : DispatchProxy
    {
        public int Calls { get; private set; }
        public Func<Task<IEnumerable<HittingSetAlgorithWithDimension>>> Load { get; set; } = () => throw new InvalidOperationException();

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            if (targetMethod?.Name == nameof(IHittingSetRepository.GetHittingSetAlgorithmWithDimensionsAsync))
            {
                Calls++;
                return Load();
            }
            if (targetMethod?.Name == nameof(IHittingSetRepository.DeleteHittingSetAlgorithmAsync))
            {
                return Task.FromResult(string.Empty);
            }
            throw new NotSupportedException();
        }
    }
}
