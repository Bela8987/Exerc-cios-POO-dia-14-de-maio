using Exercícios_POO_dia_14_do_05.Models;

Celular celular = new Celular();
celular.Marca = "Apple";
celular.Modelo = "iPhone 17";
celular.Bateria = 50;

celular.MostrarStatus();
celular.Ligar();
celular.Carregar();
celular.MostrarStatus();

Console.WriteLine("-----------------------");

Filme filme = new Filme();
filme.Titulo = "Interestelar";
filme.Genero = "Ficção Científica";
filme.Duracao = 169;

filme.ExibirInformacoes();
filme.IniciarFilme();

Console.WriteLine("-----------------------");

Jogo jogo = new Jogo();
jogo.Nome = "Minecraft";
jogo.Plataforma = "PC";
jogo.Pontuacao = 0;

jogo.Jogar();
jogo.SalvarProgresso();
jogo.MostrarPontuacao();

Console.WriteLine("-----------------------");

Carro carro = new Carro();
carro.Marca = "Volkswagen";
carro.Modelo = "Gol";
carro.VelocidadeAtual = 0;

carro.Acelerar();
carro.Acelerar();
carro.ExibirVelocidade();
carro.Frear();
carro.ExibirVelocidade();

Console.WriteLine("-----------------------");

Aluno aluno = new Aluno();
aluno.Nome = "Isabela";
aluno.Nota1 = 8;
aluno.Nota2 = 7;

aluno.VerificarAprovacao();

Console.WriteLine("-----------------------");

Retangulo retangulo = new Retangulo();
retangulo.Base = 10;
retangulo.Altura = 5;

Console.WriteLine($"Área: {retangulo.CalcularArea()}");
Console.WriteLine($"Perímetro: {retangulo.CalcularPerimetro()}");

Console.WriteLine("-----------------------");

Funcionario funcionario = new Funcionario();
funcionario.Nome = "Carlos";
funcionario.Salario = 2000;

funcionario.ExibirDados();
funcionario.AumentarSalario(10);
funcionario.ExibirDados();

Console.WriteLine("-----------------------");

Livro livro = new Livro();
livro.Titulo = "Os Sertões";
livro.Autor = "Euclides da Cunha";
livro.Disponivel = true;

livro.EmprestarLivro();
livro.DevolverLivro();

Console.WriteLine("-----------------------");

Animal animal1 = new Animal();
animal1.Nome = "Rex";
animal1.Especie = "Cachorro";

animal1.EmitirSom();

Animal animal2 = new Animal();
animal2.Nome = "Mimi";
animal2.Especie = "Gato";

animal2.EmitirSom();

Console.WriteLine("-----------------------");

Pedido pedido = new Pedido();
pedido.Numero = 1;
pedido.Produto = "Mouse";
pedido.Quantidade = 2;
pedido.PrecoUnitario = 50;

Console.WriteLine($"Total do pedido: R${pedido.CalcularTotal()}");

Console.WriteLine("-----------------------");

SistemaLoja loja = new SistemaLoja();

Produto produto1 = new Produto();
produto1.Nome = "Notebook";
produto1.Preco = 3500;

Produto produto2 = new Produto();
produto2.Nome = "Mouse";
produto2.Preco = 80;

loja.CadastrarProduto(produto1);
loja.CadastrarProduto(produto2);

loja.MostrarProdutos();

