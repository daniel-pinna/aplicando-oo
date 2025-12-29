public class Conta
{
    public Conta(Titular titular, int agencia, int numero, decimal saldo, decimal limite, string senha)
    {
        this.titular = titular;
        Agencia = agencia;
        Numero = numero;
        Saldo = saldo;
        Limite = limite;
        Senha = senha;
    }
    public Titular titular { get; set; }
    public int Agencia { get; set; }
    public int Numero { get; set; }
    public decimal Saldo { get; set; }
    public decimal Limite { get; set; }
    public string Senha { get; set; }

    public void ExibirInformacoes()
    {
        Console.WriteLine($"Titular: {titular.Nome}");
        Console.WriteLine($"Agência: {Agencia}");
        Console.WriteLine($"Número: {Numero}");
        Console.WriteLine($"Saldo: {Saldo}\n");
        Console.WriteLine($"Limite: {Limite}");
    }
}