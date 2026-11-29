public class SenhasChamadas
{
    public Senhas Head;

    public Senhas Tail;

    public int contador;

    public SenhasChamadas()
    {
        Head = Tail = null;
        contador = 0;
    }

    public string GerarSenha()
    {
        Random random = new Random();

        string letra = random.Next(2) == 0 ? "P" : "N";
        int numero = random.Next(1, 1000);

        return letra + numero.ToString("D3");
    }

    public bool SemPaciente()
    {
        if (Head == null)
            return true;
        return false;
    }

    public string ChamarSenha()
    {
        if (SemPaciente())
        {
            return "Nenhum paciente na fila.";
        }
        string senhaChamada = Head.Senha;
        Head = Head.Proximo;
        contador--;
        if (Head == null)
        {
            Tail = null;
        }
        return senhaChamada;
    }

    public bool ExisteSenha(string senha)
    {

    }

    public void InserirSenhas(Senhas aux)
    {
        if (SemPaciente())
        {
            Head = aux;
            Tail = aux;
        }
        else
        {
            Tail.Proximo = aux;
            Tail = aux;
        }
    }






}


