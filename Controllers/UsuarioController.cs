using Atividade_Lista_de_Tarefas.Data;
using Atividade_Lista_de_Tarefas.Models;
using Microsoft.AspNetCore.Mvc;
namespace Atividade_Lista_de_Tarefas.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioContext _context;

        public UsuarioController(UsuarioContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login(Usuario dadosLogin)
        {
            var loginU = _context.Usuarios.Where(u => u.Email.Equals(dadosLogin.Email) && u.Senha.Equals(dadosLogin.Senha)).ToList();


            if (loginU.Count == 0)

                return Unauthorized("Email ou Senha Incorretas");
            HttpContext.Session.SetString("email", dadosLogin.Email);
            Response.Cookies.Append("Idusado", loginU[0].Id.ToString(),

            new CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(30),
                Secure = true,
                HttpOnly = true
            });


            return Ok("Login realizado com sucesso!");
        }

        [HttpPost]
        public IActionResult CadastraCliente(Usuario usuario)
        {
            _context.Add(usuario);
            _context.SaveChanges();
            return Created("", usuario);
        }

        [HttpPut("Atualizar/{id}")]
        public IActionResult AtualizarUsuarios(int id, Usuario usuario
            )
        {
            var usuarioDoBanco = _context.Usuarios.Find(id);

            if (usuarioDoBanco == null)
                return NotFound("Usuario não encontrada.");

            usuarioDoBanco.Nome = usuario.Nome;
            usuarioDoBanco.Senha = usuario.Senha;
            usuarioDoBanco.Email = usuario.Email;
            _context.SaveChanges();

            return Ok("Atualizado");
        }



        [HttpGet]
        public IActionResult ConsultaUsuarios()
        {
            return Ok(_context.Usuarios.ToList());
        }


        [HttpGet("{id}")]
        public IActionResult ConsultarUsuarios(int id)
        {
            var usuarioDoBanco = _context.Usuarios.Find(id);

            if (usuarioDoBanco == null)
                return NotFound("Não encontrado");

            return Ok("Vou consultar uma usuario");
        }


        [HttpDelete("Deletar/{id}")]
        public IActionResult Deletarusuarios(int id)
        {
            var usuario = _context.Usuarios.Find(id);

            if (usuario == null)
                return NotFound("Usuario não encontarda");

            _context.Usuarios.Remove(usuario);
            _context.SaveChanges();


            return Ok("Deletado");
        }
    }
}