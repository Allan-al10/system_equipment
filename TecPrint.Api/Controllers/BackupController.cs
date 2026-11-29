using TecPrint.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using System.IO;

namespace TecPrint.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BackupController : ControllerBase
{
    private readonly string _connectionString;

    public BackupController(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=TecPrint;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    /// <summary>
    /// Gera um backup (.bak) do banco de dados TecPrint e retorna para download.
    /// Apenas usuários autenticados podem executar.
    /// </summary>
    [HttpGet]
    public IActionResult FazerBackup()
    {
        var pastaBackup = Path.Combine(Directory.GetCurrentDirectory(), "backups");
        Directory.CreateDirectory(pastaBackup);

        var nomeArquivo = $"TecPrint_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
        var caminhoCompleto = Path.Combine(pastaBackup, nomeArquivo);

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"BACKUP DATABASE [TecPrint] TO DISK = '{caminhoCompleto}' WITH INIT, FORMAT, STATS = 10";
        cmd.ExecuteNonQuery();

        var bytes = System.IO.File.ReadAllBytes(caminhoCompleto);
        return File(bytes, "application/octet-stream", nomeArquivo);
    }
}
