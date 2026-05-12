using Atividade_Lista_de_Tarefas.Models;
using Microsoft.EntityFrameworkCore;

namespace Atividade_Lista_de_Tarefas.Data

{
    public class UsuarioContext : DbContext
    {
        public UsuarioContext(DbContextOptions<UsuarioContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Tarefa> Tarefas { get; set; }
        public object Usuario { get; internal set; }
    }
}