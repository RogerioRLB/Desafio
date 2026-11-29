public class Senhas
{
    public string Senha { get; set; }

    public Senhas? Proximo;

    public Senhas(string senha)
    {
        Senha = senha;
        Proximo = null;

    }
}

