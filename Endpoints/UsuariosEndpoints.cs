using API_de_Gestão_de_Usuários.DTOs;
using API_de_Gestão_de_Usuários.Responses;
using API_de_Gestão_de_Usuários.Services;

namespace API_de_Gestão_de_Usuários.Endpoints;

public static class UsuariosEndpoints
{
    public static RouteGroupBuilder MapUsuariosEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/v1/usuarios");

        grupo.MapPost("", Criar)
            .WithName("CriarUsuario");

        grupo.MapGet("", Listar)
            .WithName("ListarUsuarios");

        grupo.MapGet("/{id:guid}", BuscarPorId)
            .WithName("BuscarUsuarioPorId");

        grupo.MapPut("/{id:guid}", Atualizar)
            .WithName("AtualizarUsuario");

        grupo.MapPatch("/{id:guid}/desativacao", Desativar)
            .WithName("DesativarUsuario");

        return grupo;
    }

    private static IResult Criar(
        CriarUsuarioDto? dto,
        IUsuarioService service,
        HttpContext context)
    {
        if (dto is null)
        {
            throw new UsuarioValidationException("O corpo da requisição é obrigatório.");
        }

        var usuario = service.Criar(dto);
        var resposta = ApiResponseFactory.Create(context, ParaResposta(usuario));

        return Results.Created($"/api/v1/usuarios/{usuario.Id}", resposta);
    }

    private static IResult Listar(IUsuarioService service, HttpContext context)
    {
        var resposta = ApiResponseFactory.Create(
            context,
            service.Listar().Select(ParaResposta).ToList());

        return Results.Ok(resposta);
    }

    private static IResult BuscarPorId(Guid id, IUsuarioService service, HttpContext context)
    {
        var usuario = service.BuscarPorId(id);

        if (usuario is null)
        {
            throw new UsuarioNaoEncontradoException();
        }

        return Results.Ok(ApiResponseFactory.Create(context, ParaResposta(usuario)));
    }

    private static IResult Atualizar(
        Guid id,
        AtualizarUsuarioDto? dto,
        IUsuarioService service,
        HttpContext context)
    {
        if (dto is null)
        {
            throw new UsuarioValidationException("O corpo da requisição é obrigatório.");
        }

        var usuario = service.Atualizar(id, dto);

        return Results.Ok(ApiResponseFactory.Create(context, ParaResposta(usuario)));
    }

    private static IResult Desativar(Guid id, IUsuarioService service, HttpContext context)
    {
        var usuario = service.Desativar(id);

        if (usuario is null)
        {
            throw new UsuarioNaoEncontradoException();
        }

        return Results.Ok(ApiResponseFactory.Create(context, ParaResposta(usuario)));
    }

    private static UsuarioResponseDto ParaResposta(Models.Usuario usuario)
    {
        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Ativo = usuario.Ativo,
            CriadoEm = usuario.CriadoEm,
            AtualizadoEm = usuario.AtualizadoEm,
            Cargo = usuario.Cargo
        };
    }
}
