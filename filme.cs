namespace atividade_2DS.AtividadeFilme
{
    public class Filme
    {
        public string? Titulo { get; }
        public int? Duracao { get; }
        public Categoria Genero { get; }

        public Filme(string? titulo, int? duracao, Categoria genero)
        {
            Genero = genero;
            Titulo = titulo;
            Duracao = duracao;
        }

        public void Exibir()
        {
            if (Titulo == "" || Titulo == null)
            {
                Console.WriteLine("Erro: Esse filme deve conter um título.");
            }
            else if (Duracao <= 0 || Duracao == null)
            {
                Console.WriteLine("Erro: A duração desse filme deve ser maior que zero.");
            }
            else
            {
                Console.WriteLine("=================================================================");
                Console.WriteLine($"|Filme: {Titulo} | Duracao: {Duracao} min | Genero: {Genero.Nome}");
                Console.WriteLine("=================================================================");

            }
        }
    }
}