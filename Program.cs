ClienteVIP cliente1 = new ClienteVIP("Renata", 32, "Ouro", "VIP123A");
ClienteVIP cliente2 = new ClienteVIP("Leonardo", 40, "Diamante", "VIP789X");
ClienteBasico cliente3 = new ClienteBasico("Leonardo", 40, "BAS800X");
ClienteBasico cliente4 = new ClienteBasico("Leandro", 42, "BAS789X");

var clientes = new List<IExibir> { cliente1, cliente2, cliente3, cliente4 };
var central = new CentralExibicao(clientes);
central.ExibirTodos();

interface IExibir
{
  string TipoCliente{get;}
  void ExibirInf();
}
abstract class Pessoa
{
  public string Nome { get; private set; }
  public int Idade { get; private set; }
  public Pessoa(string nome, int idade)
  {
    if (string.IsNullOrWhiteSpace(nome))
    {
      throw new ArgumentNullException(nameof(nome));
    }
    if (idade <= 0)
    {
      throw new ArgumentOutOfRangeException(nameof(idade));
    }
    Nome = nome;
    Idade = idade;
  }
}
class ClienteVIP : Pessoa, IExibir
{

  public string TipoCliente=>"VIP";
  public string Fidelidade { get; private set; }
  public string Codigo { get; private set; }
  public ClienteVIP(string nome, int idade, string fidelidade, string codigo) : base(nome, idade)
  {
    if (string.IsNullOrWhiteSpace(fidelidade))
    {
      throw new ArgumentNullException(nameof(fidelidade));
    }
    if (string.IsNullOrWhiteSpace(codigo))
    {
      throw new ArgumentNullException(nameof(codigo));
    }
    Fidelidade = fidelidade;
    Codigo = codigo;
  }
  public void ExibirInf()
  {
    System.Console.WriteLine("-----------------------------");
    System.Console.WriteLine($"Bem vindo cliente vip:{Nome}");
    System.Console.WriteLine($"Idade:{Idade}");
    System.Console.WriteLine($"Nível de fidelidade:{Fidelidade}");
    System.Console.WriteLine($"Código Vip:{Codigo}\n");
  }
}
class ClienteBasico : Pessoa, IExibir
{
  public string TipoCliente=>"Basico";
  public string Codigo { get; private set; }
  public ClienteBasico(string nome, int idade, string codigo) : base(nome, idade)
  {
    if (string.IsNullOrWhiteSpace(codigo))
    {
      throw new ArgumentNullException(nameof(codigo));
    }
    Codigo = codigo;
  }
  public void ExibirInf()
  {
    System.Console.WriteLine("-----------------------------");
    System.Console.WriteLine($"Bem vindo cliente:{Nome}");
    System.Console.WriteLine($"Idade:{Idade}");
    System.Console.WriteLine($"Código :{Codigo}\n");
  }
}
class CentralExibicao
{
  private readonly IEnumerable<IExibir> _exibirInf;
  public CentralExibicao(IEnumerable<IExibir> exibirInf)
  {
    _exibirInf = exibirInf ?? throw new ArgumentNullException(nameof(exibirInf));
  }
  public void ExibirTodos()
  {
    foreach (var c in _exibirInf)
    {
      c.ExibirInf();
    }
  }
  public void ExibirTipo(string tipo)
  {
    if(string.IsNullOrWhiteSpace(tipo))
    {
      throw new ArgumentNullException(nameof(tipo));
  }
  foreach ( var c in _exibirInf)
    {
      if (string.Equals(c.TipoCliente, tipo, StringComparison.OrdinalIgnoreCase))
      {
        c.ExibirInf();
      }
    }

  }

}







