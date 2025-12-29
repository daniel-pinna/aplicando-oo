public class Episodio
{
    public string Titulo { get; }
    public string Resumo => $"{Ordem}. {Titulo} - ({Duracao} min) - {string.Join(", ", Convidados)}";
    public int Duracao { get; }
    public int Ordem { get; }

    private List<string> Convidados { get; } = new List<string>();

    public Episodio(string titulo, int duracao, int ordem)
    {
        Titulo = titulo;
        Duracao = duracao;
        Ordem = ordem;
    }

    public void AdicionarConvidado(string convidado)
    {
        Convidados.Add(convidado);
    }
}