namespace GestaoWeb.Models
{
    public class Aluno : Base
    {
        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public decimal Notas { get; set; }

        int cal = 10;

        //ctrl + k > c = Comenta as linhas selecionadas
        //ctrl + k > u = Remove o "//" das linhas 
    }
}
