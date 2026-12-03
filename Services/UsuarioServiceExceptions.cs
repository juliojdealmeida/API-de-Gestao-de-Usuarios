namespace API_de_Gestão_de_Usuários.Services;

public sealed class UsuarioValidationException(string message) : Exception(message);

public sealed class EmailDuplicadoException : Exception
{
    public EmailDuplicadoException()
        : base("O e-mail informado já está cadastrado.")
    {
    }
}

public sealed class UsuarioNaoEncontradoException : Exception
{
}
