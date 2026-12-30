using System.Data;
using BioAlgorithm.Data.Contract.HittingSet.Data.Contract;
using BioAlgorithm.Data.Contract.HittingSet.Data.Contract.Interfaces;
using Dapper;
using HittingSet.Data.Contract;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using AdoRepository = BioAlgorithm.Data.HittingSet.Data.HittingSetRepository;

namespace BioAlgorithm.Dapper.Data.HittingSet.Data;

public sealed class HittingSetRepository : IHittingSetRepository
{
    private readonly string _connectionString;
    private readonly AdoRepository _queries;
    private readonly Dictionary<long, (string InputData, string Result)> _isomorphic = [];
    private readonly Dictionary<long, int> _typeTasks = [];

    public HittingSetRepository(string? connectionString = null)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddXmlFile("app.config")
            .Build();
        _connectionString = connectionString
            ?? configuration.GetSection("ConnectionStrings").GetSection("BioAlgorithm").Value
            ?? throw new InvalidOperationException("ConnectionStrings:BioAlgorithm is not configured.");
        _queries = new AdoRepository(_connectionString);
    }

    public Task<string> DeleteHittingSetAlgorithmGroupAsync(HittingSetAlgorithmGroupDimension item)
    {
        return DeleteAsync(item.Algorithm, item.NumberOfSet, item.Dimension, item.MaxCount);
    }

    public Task<string> DeleteHittingSetInputGroupAsync(HittingSetInputGroup item)
    {
        return DeleteInputAsync(item.NumberOfSet, item.Dimension, item.MaxCount);
    }

    public Task<string> DeleteHittingSetAlgorithmAsync(HittingSetAlgorithmGroup item)
    {
        return DeleteAsync(item.Algorithm);
    }

    public Task<string> DeleteAsync(string algorithm, int? numberOfSet = null, int? dimension = null, decimal? maxCount = null)
    {
        DynamicParameters parameters = new();
        parameters.Add("@Dimension", dimension, DbType.Int32);
        parameters.Add("@Algorithm", algorithm, DbType.AnsiString);
        parameters.Add("@NumberOfSet", numberOfSet, DbType.Int32);
        parameters.Add("@MaxCount", maxCount, DbType.Int64);
        return ExecuteAsync("dbo.deleteHittingSetPerfomance", parameters);
    }

    public Task<string> DeleteInputAsync(int? numberOfSet = null, int? dimension = null, decimal? maxCount = null)
    {
        DynamicParameters parameters = new();
        parameters.Add("@Dimension", dimension, DbType.Int32);
        parameters.Add("@NumberOfSet", numberOfSet, DbType.Int32);
        parameters.Add("@MaxCount", maxCount, DbType.Int64);
        return ExecuteAsync("dbo.deleteHittingSetInput", parameters);
    }
    public async Task<string> UpdateIsomorphicAsync(long id, string inputData, string result, bool isBipart = false)
    {
        _isomorphic.Add(id, (inputData, result));
        if (_isomorphic.Count < 1000)
        {
            return string.Empty;
        }

        string error = await SaveIsomorphicAsync(isBipart);
        _isomorphic.Clear();
        return error;
    }

    public async Task<string> CompleteUpdateIsomorphicAsync(bool isBipart = false)
    {
        string error = await SaveIsomorphicAsync(isBipart);
        _isomorphic.Clear();
        return error;
    }

    public async Task<string> UpdateTypeTaskAsync(long id, int typeTask)
    {
        _typeTasks.Add(id, typeTask);
        if (_typeTasks.Count < 1000)
        {
            return string.Empty;
        }

        string error = await SaveTypeTaskAsync();
        _typeTasks.Clear();
        return error;
    }

    public async Task<string> CompleteUpdateTypeTaskAsync()
    {
        string error = await SaveTypeTaskAsync();
        _typeTasks.Clear();
        return error;
    }
    private Task<string> SaveIsomorphicAsync(bool isBipart)
    {
        DataTable table = new();
        table.Columns.Add("Id", typeof(long));
        table.Columns.Add("InputData", typeof(string));
        table.Columns.Add("Result", typeof(string));
        foreach (var item in _isomorphic)
        {
            table.Rows.Add(item.Key, item.Value.InputData, item.Value.Result);
        }
        DynamicParameters parameters = new();
        parameters.Add("@UpdateIsomorphics", table.AsTableValuedParameter("dbo.UpdateIsomorphicType"));
        parameters.Add("@IsBipart", isBipart, DbType.Boolean);
        return ExecuteAsync("dbo.spUpdateIsomorphic", parameters);
    }

    private Task<string> SaveTypeTaskAsync()
    {
        DataTable table = new();
        table.Columns.Add("Id", typeof(long));
        table.Columns.Add("TypeTask", typeof(int));
        foreach (var item in _typeTasks)
        {
            table.Rows.Add(item.Key, item.Value);
        }
        DynamicParameters parameters = new();
        parameters.Add("@UpdateTypeTask", table.AsTableValuedParameter("dbo.UpdateTypeTaskType"));
        return ExecuteAsync("dbo.spUpdateTypeTask", parameters);
    }

    private async Task<string> ExecuteAsync(string procedure, DynamicParameters parameters)
    {
        try
        {
            await using SqlConnection connection = new(_connectionString);
            await connection.ExecuteAsync(procedure, parameters, commandType: CommandType.StoredProcedure, commandTimeout: 300);
            return string.Empty;
        }
        catch (Exception exception)
        {
            return exception.ToString();
        }
    }

    public Task<List<HittingSetAlgorithmGroupDimension>> GetHittingSetAlgorithmGroupDimensionsAsync(string sort)
    {
        return _queries.GetHittingSetAlgorithmGroupDimensionsAsync(sort);
    }

    public Task<List<HittingSetInputGroup>> GetHittingSetInputGroupAsync(string sort)
    {
        return _queries.GetHittingSetInputGroupAsync(sort);
    }

    public Task<List<HittingSetAlgorithmGroup>> GetAlgorithmsAsync()
    {
        return _queries.GetAlgorithmsAsync();
    }

    public async Task<IEnumerable<HittingSetAlgorithWithDimension>> GetHittingSetAlgorithmWithDimensionsAsync()
    {
        return await _queries.GetHittingSetAlgorithmWithDimensionsAsync();
    }

    public Task<List<HittingSetPerfomance>> GetHittingSetPerformanceListAsync(HittingSetPerfomanceFilter filter, string order)
    {
        return _queries.GetHittingSetPerformanceListAsync(filter, order);
    }

    public Task<List<HittingSetPerfomanceCompare>> GetHittingSetPerformanceCompareListAsync(HittingSetPerfomanceCompareFilter filter)
    {
        return _queries.GetHittingSetPerformanceCompareListAsync(filter);
    }

    public Task ClearIsomorphicAsync(HittingSetPerfomanceFilter filter, bool isBipart = false)
    {
        return _queries.ClearIsomorphicAsync(filter, isBipart);
    }

    public Task<List<HittingSetInputDao>> GetHittingSetInputsAsync(HittingSetPerfomanceFilter filter, string order)
    {
        return _queries.GetHittingSetInputsAsync(filter, order);
    }

    public Task ClearTaskTypeAsync(HittingSetPerfomanceFilter filter)
    {
        return _queries.ClearTaskTypeAsync(filter);
    }

    public Task<List<(string Algorithname, int Count)>> GetGeedyAlgorithmGroupDimensionsAsync(int dimension, int numberOfSet, long maxCount)
    {
        return _queries.GetGeedyAlgorithmGroupDimensionsAsync(dimension, numberOfSet, maxCount);
    }

    public Task SetGeedyComparisonAsync(int dimension, int numberOfSet, long maxCount)
    {
        return _queries.SetGeedyComparisonAsync(dimension, numberOfSet, maxCount);
    }

    public Task<List<InputDataGreedyComparison>> GetInputDataGreedyComparisonsAsync(HittingSetPerfomanceFilter filter, string order)
    {
        return _queries.GetInputDataGreedyComparisonsAsync(filter, order);
    }

    public Task<List<InputDataSlim>> GetInputDataAsync(int dimension, int numberOfSet, long maxCount)
    {
        return _queries.GetInputDataAsync(dimension, numberOfSet, maxCount);
    }
}
