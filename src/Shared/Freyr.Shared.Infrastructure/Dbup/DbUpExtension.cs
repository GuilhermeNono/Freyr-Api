using System.Reflection;
using System.Text.RegularExpressions;
using DbUp;
using DbUp.Engine;
using DbUp.Support;
using Freyr.Shared.Kernel.Exceptions.Http.Internal;
using Freyr.Shared.Kernel.Helpers;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

namespace Freyr.Shared.Infrastructure.Dbup;

public static class DbUpExtension
{
    private const string ServerConnectionName = "DefaultConnection";

    private static IApplicationBuilder RunMainDbUp(this IApplicationBuilder application, IConfiguration configuration)
    {
        Console.WriteLine("| Checando arquivos de migração do Banco |");

        var connectionString = configuration.GetConnectionString(ServerConnectionName);

        Console.WriteLine($"ConnectionString obtida: {(string.IsNullOrEmpty(connectionString) ? "NULA ou VAZIA" : "OK")}");

        if (string.IsNullOrEmpty(connectionString))
        {
            Console.WriteLine($"Tentando buscar ConnectionString com chave: ConnectionStrings:{ServerConnectionName}");
            connectionString = configuration[$"ConnectionStrings:{ServerConnectionName}"];
            Console.WriteLine($"Resultado: {(string.IsNullOrEmpty(connectionString) ? "NULA ou VAZIA" : "OK")}");
        }

        RunMigration(connectionString);

        Console.WriteLine("| Checagem de migração do Banco Finalizada |\n");

        return application;
    }
    
    private static UpgradeEngine ConfigureEngine(string connectionString) => DeployChanges.To
        .PostgresqlDatabase(connectionString)
        .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
        .WithFilter(new ExecutionOrderScriptFilter())
        .WithTransactionPerScript()
        .LogToConsole()
        .Build();

    private static MigrationStatusEnum RunMigration(string? connectionString)
    {
        if(string.IsNullOrEmpty(connectionString))
            throw new MigrationConnectionException(connectionString);
        
        EnsureDatabase.For.PostgresqlDatabase(connectionString);

        var upgrader = ConfigureEngine(connectionString);

        var result = upgrader.PerformUpgrade();
        
        if (!result.Successful)
            throw new DatabaseMigrationFailed(result.Error.Message);
        
        return result.Successful ? MigrationStatusEnum.Successful : MigrationStatusEnum.Failed;
    }

    public static void AddMigrationService(this IApplicationBuilder application, IConfiguration configuration) =>
        application
            .RunMainDbUp(configuration);
}

public class ExecutionOrderScriptFilter : IScriptFilter
{
    private const string ScriptFileName = "script";
    private const string TempScriptFileName = "Temp";

    public IEnumerable<SqlScript> Filter(
        IEnumerable<SqlScript> sorted,
        HashSet<string> executedScriptNames,
        ScriptNameComparer comparer)
    {
        var sortedScripts = sorted
            .Where(s => s.SqlScriptOptions.ScriptType == ScriptType.RunAlways ||
                        !executedScriptNames.Contains(s.Name, comparer)).Where(x =>
                !EnvironmentHelper.IsProductionEnvironment || x.Name.Contains(ScriptFileName) ||
                (!x.Name.Contains(ScriptFileName) && !x.Name.Contains(TempScriptFileName)))
            .OrderBy(str => IsTemporary(str.Name))
            .ThenBy(str => ExtractVersion(str.Name));

        return sortedScripts;
    }

    private static Version ExtractVersion(string scriptName)
    {
        var match = Regex.Match(scriptName, @"\d+(\.\d+)+");
        return match.Success ? Version.Parse(match.Value) : new Version(0, 0, 0);
    }

    private static bool IsTemporary(string scriptName) =>
        scriptName.Contains(TempScriptFileName, StringComparison.OrdinalIgnoreCase);
}

public enum MigrationStatusEnum
{
    Failed,
    Successful
}