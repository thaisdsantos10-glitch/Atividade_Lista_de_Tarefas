namespace Atividade_Lista_de_Tarefas.Models
{
    public class Tarefa
    {
        public int Id { get; set; }
        public int IdPessoas { get; set; }
        public string Descrição { get; set; }
        public string Statuss { get; set; }

    }
}