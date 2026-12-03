using API_de_Gestão_de_Usuários.DTOs;
using API_de_Gestão_de_Usuários.Models;

namespace API_de_Gestão_de_Usuários.Services;

public interface IUsuarioService
{
    Usuario Criar(CriarUsuarioDto dto);

    List<Usuario> Listar();

    Usuario? BuscarPorId(Guid id);

    Usuario Atualizar(Guid id, AtualizarUsuarioDto dto);

    Usuario? Desativar(Guid id);
}