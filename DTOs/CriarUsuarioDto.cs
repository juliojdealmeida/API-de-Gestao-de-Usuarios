namespace API_de_Gestão_de_Usuários.DTOs;

public class CriarUsuarioDto
{
    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Senha { get; set; } = string.Empty;

    public string? Cargo { get; set; }
}