using TecPrint.Web.Services;
using TecPrint.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace TecPrint.Web.Controllers;

public class OrdensController : Controller
{
    private readonly ApiService _api;

    public OrdensController(ApiService api) => _api = api;

    public async Task<IActionResult> Index(string? status, int? clienteId)
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");

        var ordens = await _api.ListarOrdensAsync(status, clienteId);
        ViewBag.StatusSelecionado = status;
        ViewBag.ClienteIdSelecionado = clienteId;
        return View(ordens ?? new List<dynamic>());
    }

    public async Task<IActionResult> Detalhes(int id)
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");

        var ordemElement = await _api.ObterOrdemAsync(id);
        if (ordemElement == null) return NotFound();

        // Extrair o campo "Ordem" do JsonElement retornado pela API
        var ordemJson = ordemElement.Value.GetProperty("Ordem").GetRawText();
        var ordem = JsonSerializer.Deserialize<OrdemViewModel>(ordemJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (ordem == null) return NotFound();

        var defeitos = await _api.ListarDefeitosAsync(id);
        var registros = await _api.ListarRegistrosAsync(id);
        ViewBag.Defeitos = defeitos ?? new List<dynamic>();
        ViewBag.Registros = registros ?? new List<dynamic>();

        return View(ordem);
    }

    public async Task<IActionResult> Novo()
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");

        var clientes = await _api.ListarClientesAsync();
        ViewBag.Clientes = clientes ?? new List<dynamic>();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Novo(int clienteId, int? equipamentoId, string descricaoProblema)
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");

        var sucesso = await _api.CriarOrdemAsync(clienteId, equipamentoId, descricaoProblema);
        if (sucesso != true)
        {
            ModelState.AddModelError(string.Empty, "Erro ao criar ordem de serviço.");
            var clientes = await _api.ListarClientesAsync();
            ViewBag.Clientes = clientes ?? new List<dynamic>();
            return View();
        }

        TempData["Sucesso"] = "Ordem de serviço criada com sucesso.";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> AlterarStatus(int id, string novoStatus)
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");

        var sucesso = await _api.AtualizarStatusAsync(id, novoStatus);
        if (sucesso != true)
        {
            TempData["Erro"] = "Erro ao atualizar status.";
        }
        return RedirectToAction("Detalhes", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> AdicionarRegistro(int ordemServicoId, string texto)
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");

        await _api.CriarRegistroAsync(ordemServicoId, texto);
        return RedirectToAction("Detalhes", new { id = ordemServicoId });
    }

    [HttpPost]
    public async Task<IActionResult> AdicionarDefeito(int ordemServicoId, string descricao)
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");

        await _api.CriarDefeitoAsync(ordemServicoId, descricao);
        return RedirectToAction("Detalhes", new { id = ordemServicoId });
    }

    // ========== CADASTRO DE CLIENTE ==========
    public async Task<IActionResult> CadastroCliente()
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CadastroCliente(string nome, string telefone, string endereco, string documento)
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");

        var sucesso = await _api.CriarClienteAsync(nome, telefone, endereco, documento);
        if (sucesso != true)
        {
            ModelState.AddModelError(string.Empty, "Erro ao cadastrar cliente.");
            return View();
        }

        TempData["Sucesso"] = "Cliente cadastrado com sucesso.";
        return RedirectToAction("Novo");
    }

    // ========== EDIÇÃO DE ORDEM ==========
    public async Task<IActionResult> Editar(int id)
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");

        var ordem = await _api.ObterOrdemAsync(id);
        if (ordem == null) return NotFound();

        var clientes = await _api.ListarClientesAsync();
        ViewBag.Clientes = clientes ?? new List<dynamic>();
        return View(ordem);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, int clienteId, int? equipamentoId, string descricaoProblema, string valorOrcamento, string valorFinal, string dataPrevisao, string observacoes)
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");

        var sucesso = await _api.AtualizarOrdemAsync(id, clienteId, equipamentoId, descricaoProblema, valorOrcamento, valorFinal, dataPrevisao, observacoes);
        if (sucesso != true)
        {
            TempData["Erro"] = "Erro ao atualizar ordem de serviço.";
            return RedirectToAction("Editar", new { id });
        }

        TempData["Sucesso"] = "Ordem atualizada com sucesso.";
        return RedirectToAction("Detalhes", new { id });
    }

    // ========== BACKUP ==========
    public async Task<IActionResult> Backup()
    {
        if (!User.Identity!.IsAuthenticated) return RedirectToAction("Login", "Account");

        var resultado = await _api.FazerBackupAsync();
        if (!resultado.Sucesso || resultado.Arquivo == null)
        {
            TempData["Erro"] = resultado.Erro ?? "Erro ao gerar backup do banco de dados.";
            return RedirectToAction("Index");
        }

        return File(resultado.Arquivo, "application/octet-stream", resultado.NomeArquivo);
    }
}
