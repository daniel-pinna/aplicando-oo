public class Banda
{
    public Banda(string nome)
    {
        Nome = nome;
    }
    public string Nome { get; }
    private List<Album> Albums = new List<Album>();

    public void AdicionarAlbum(Album album)
    {
        Albums.Add(album);
    }

    public void ExibirDiscografia()
    {
        Console.WriteLine($"Discografia da banda: {Nome}");
        foreach (Album album in Albums)
        {
            Console.WriteLine($"O álbum: {album.Nome}, tem duração total de {album.DuracaoTotal} segundos.");
        }
    }
}