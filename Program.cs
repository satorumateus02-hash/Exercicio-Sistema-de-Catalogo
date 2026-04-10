using atividade_2DS.AtividadeFilme;

class Program
{
    static void Main(string[] args)
    {

        Categoria A = new Categoria("Ação");
        Categoria B = new Categoria("Drama");


        Filme filme1 = new Filme("Vingadores", 143, A);
        Filme filme2 = new Filme("O Poderoso Chefao", 175, B);
        Filme filme3 = new Filme("Velozes e Furiosos", 130, A);

        filme1.Exibir();
        filme2.Exibir();
        filme3.Exibir();
    }
}
