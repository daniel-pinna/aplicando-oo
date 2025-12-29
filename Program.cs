// Banda queen = new Banda("Queen");

// Album albumDoQueen = new Album("A night at the opera");

// Musica musica1 = new Musica(queen, "Bohemian Rhapsody")
// {
//     Duracao = 354,
//     Disponivel = false
// };

// Musica musica2 = new Musica(queen, "Love of my life");
// musica2.Duracao = 220;
// musica2.Disponivel = true;

// albumDoQueen.AdicionarMusica(musica1);
// albumDoQueen.AdicionarMusica(musica2);
// queen.AdicionarAlbum(albumDoQueen);

// musica1.ExibirFichaTecnica();
// musica2.ExibirFichaTecnica();
// albumDoQueen.ExibirMusicas();
// queen.ExibirDiscografia();



// Endereco endereco = new Endereco();
// endereco.Logradouro = "Rua das Flores";
// endereco.Numero = "123";
// endereco.Cidade = "Rio de Janeiro";
// endereco.Estado = "RJ";

// Titular titular = new Titular("Daniel", "123.456.789-00", endereco);
// titular.Nome = "Daniel";
// titular.Cpf = "123.456.789-00";
// titular.Endereco = endereco;

// Conta conta = new Conta(titular, 1234, 56789, 1000.50m, 500.00m, "senhaSegura");
// conta.Agencia = 1234;
// conta.Numero = 56789;
// conta.Saldo = 1000.50m;
// conta.Limite = 500.00m;
// conta.titular = titular;

// Console.WriteLine($"Informações do Titular da Conta: {conta.titular.Nome} | {conta.titular.Cpf}");

Episodio episodio1 = new Episodio("Introdução ao Podcast", 30, 2);
episodio1.AdicionarConvidado("Alice");
episodio1.AdicionarConvidado("Bob");


Episodio episodio2 = new Episodio("Entrevista com Especialista", 45, 1);
episodio2.AdicionarConvidado("Dra. Carol");
episodio2.AdicionarConvidado("Dr. André");
episodio2.AdicionarConvidado("Dr. Gustavo");


Podcast podcast = new Podcast("Tech Talks", "Daniel Silva");
podcast.AdicionarEpisodio(episodio1);
podcast.AdicionarEpisodio(episodio2);
podcast.ExibirDetalhes();