

using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Sistema_Login.Data;
using Sistema_Login.Services;

namespace Sistema_Login.Controllers;
public class LoginController : Controller
{
    private readonly AppDbContext _context;

    public LoginController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Entrar(string email, string senha)
    {
        // IsNullOrWhiteSpace verifica se é nulo, vazio ou só espaços.
        if(string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
        {
            ViewBag.Erro = "Preencha todos os campos.";
            return View("Index");
        }

        // Hash da senha digitada
        byte[] senhaDigitadaHash = HashService.GerarHashBytes(senha);

        // Buscar usuário pelo email
        // FirtOrDefault => procura o usuário pelo email, se não encontrar retorna null
        var usuario = _context.Usuarios.FirstOrDefault(usuario => usuario.Email == email);

        if(usuario == null)
        {
            ViewBag.Erro = "E-mail ou senha incorretos.";
            return View("Index");
        }

        // Comparar byte a byte da senha
        if(!usuario.SenhaHash.SequenceEqual(senhaDigitadaHash))
        {
            ViewBag.Erro = "E-mail ou senha incorretos.";
            return View("Index");
        }

        // Login estiver OK => salva na sessão
        HttpContext.Session.SetString("UsuarioNome", usuario.NomeCompleto);
        HttpContext.Session.SetInt32("UsuarioId", usuario.Id);

        // Retorna para a index da home, não da login
        return RedirectToAction("Index", "Home");
        }

        public IActionResult Sair()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
}