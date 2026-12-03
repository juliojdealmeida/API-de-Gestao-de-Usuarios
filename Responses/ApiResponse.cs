namespace API_de_Gestão_de_Usuários.Responses;

public sealed class ApiResponse<T>(T dadosResposta, DateTime timestampResposta, long tempoDaResposta)
{
    public T DadosResposta { get; } = dadosResposta;

    public DateTime TimestampResposta { get; } = timestampResposta;

    public string TempoDaResposta { get; } = $"{tempoDaResposta} ms";
}

public sealed class ApiError(string codigo, string mensagem)
{
    public string Codigo { get; } = codigo;

    public string Mensagem { get; } = mensagem;
}
