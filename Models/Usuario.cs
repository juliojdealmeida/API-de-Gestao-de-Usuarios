using static System.Runtime.InteropServices.JavaScript.JSType;

namespace API_de_Gestão_de_Usuários.Models;

//O que cada propriedade significa?
//Propriedade Função : Id Identificador único do usuário
//Nome : Nome do usuário
//Email : Email do usuário
//SenhaHash : Senha protegida por hash
//Ativo : Indica se está ativo
//CriadoEm :  Data de cadastro
//AtualizadoEm : Última alteração
//Cargo Campo : opcional

public class Usuario
{
    public Guid Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string SenhaHash { get; set; } = string.Empty;

    public bool Ativo { get; set; }

    public DateTime CriadoEm { get; set; }

    public DateTime? AtualizadoEm { get; set; }

    public string? Cargo { get; set; }
}