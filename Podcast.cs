public class Podcast
{
    public string Nome { get; }
    public string Host { get; }
    public int TotalEpisodios => Episodios.Count;
    private List<Episodio> Episodios { get; } = new List<Episodio>();

    public Podcast(string nome, string host)
    {
        Nome = nome;
        Host = host;
    }

    public void AdicionarEpisodio(Episodio episodio)
    {
        Episodios.Add(episodio);
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Podcast: {Nome} apresentado por {Host}\n");
        Console.WriteLine("Episódios:");

        foreach (var episodio in Episodios.OrderBy(e => e.Ordem))
        {
            Console.WriteLine($"Resumo: {episodio.Resumo}");
            
        }
        System.Console.WriteLine($"\nEste podcast possui {TotalEpisodios} episódios no total.");
    }
}