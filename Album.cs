public class Album
{
    public Album(string nome)
    {
        Nome = nome;
    }
    private List<Musica> musicas = new List<Musica>();
    public string Nome { get;}
    public int DuracaoTotal => musicas.Sum(m => m.Duracao);

    public void AdicionarMusica(Musica musica)
    {
        musicas.Add(musica);
    }

    public void ExibirMusicas()
    {
        Console.WriteLine($"\nLista de músicas do álbum: {Nome}");
        foreach (var musica in musicas)
        {
            // musica.ExibirNomeEArtista();
            Console.WriteLine($"Música: {musica.Nome}");
        }
        System.Console.WriteLine($"\nPara ouvir este álbum inteiro você precisa de: {DuracaoTotal} segundos");
    }
}