public class Carro
{
    public string Fabricante { get; set; }
    public string Modelo { get; set; }
    public int Ano { 
        get => Ano; 
        set
        {
            if (value < 1960 || value > 2023)
            {
                Console.WriteLine("Valor inválido, insira um ano entre 1960 e 2023");
            }
            Ano = value;
        }
    }
    public int QuantidadePortas { get; set; }
    public int Velocidade { get; set; }
    public string DescricaoDetalhada => $"Modelo do carro: {this.Fabricante} {this.Modelo} {this.Ano}";


    public void exibirInformacoes(){
        Console.WriteLine($"Informações do carro: {Fabricante} {Modelo}, {QuantidadePortas} portas, {Ano}");
    }
    public void acelerar()
    {
        Console.WriteLine("O carro acelerou");
    }

    public void frear()
    {
        Console.WriteLine("O carro freou");
    }

    public void buzinar()
    {
        Console.WriteLine("O carro buzinou");
    }
}