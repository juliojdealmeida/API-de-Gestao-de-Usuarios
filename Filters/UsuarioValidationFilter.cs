using API_de_Gestão_de_Usuários.DTOs;
using API_de_Gestão_de_Usuários.Services;

namespace API_de_Gestão_de_Usuários.Filters;

public sealed class UsuarioValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        foreach (var argument in context.Arguments)
        {
            switch (argument)
            {
                case CriarUsuarioDto dto:
                    ValidarCadastro(dto);
                    break;
                case AtualizarUsuarioDto dto:
                    ValidarAtualizacao(dto);
                    break;
            }
        }

        return await next(context);
    }

    private static void ValidarCadastro(CriarUsuarioDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome) ||
            string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Senha))
        {
            throw new UsuarioValidationException("Nome, e-mail e senha são obrigatórios.");
        }

        if (dto.Senha.Length < 8)
        {
            throw new UsuarioValidationException("A senha deve ter pelo menos 8 caracteres.");
        }
    }

    private static void ValidarAtualizacao(AtualizarUsuarioDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Email))
        {
            throw new UsuarioValidationException("Nome e e-mail são obrigatórios.");
        }
    }
}
