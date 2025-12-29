public class Titular
{
    public Titular(string nome, string cpf, Endereco endereco)
    {
        Nome = nome;
        Cpf = cpf;
        Endereco = endereco;
    }
    public string Nome { get; set; }
    public string Cpf { get; set; }
    public Endereco Endereco { get; set; }
}