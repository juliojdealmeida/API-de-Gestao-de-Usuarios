using System.Collections.Concurrent;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using API_de_Gestão_de_Usuários.DTOs;
using API_de_Gestão_de_Usuários.Models;

namespace API_de_Gestão_de_Usuários.Services;

public class UsuarioService : IUsuarioService
{
    private readonly ConcurrentDictionary<Guid, Usuario> _usuarios = new();
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly object _sync = new();

    public UsuarioService(IPasswordHasher<Usuario> passwordHasher)
    {
        _passwordHasher = passwordHasher;
    }

    public Usuario Criar(CriarUsuarioDto dto)
    {
        ValidarNome(dto.Nome);
        ValidarEmail(dto.Email);

        if (string.IsNullOrWhiteSpace(dto.Senha) || dto.Senha.Length < 8)
        {
            throw new UsuarioValidationException("A senha deve ter pelo menos 8 caracteres.");
        }

        var email = dto.Email.Trim();

        lock (_sync)
        {
            VerificarEmailDisponivel(email, null);

            var usuario = new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = dto.Nome.Trim(),
                Email = email,
                Ativo = true,
                CriadoEm = DateTime.UtcNow,
                Cargo = NormalizarCargo(dto.Cargo)
            };

            usuario.SenhaHash = _passwordHasher.HashPassword(usuario, dto.Senha);
            _usuarios.TryAdd(usuario.Id, usuario);

            return usuario;
        }
    }

    public List<Usuario> Listar()
    {
        lock (_sync)
        {
            return _usuarios.Values.ToList();
        }
    }

    public Usuario? BuscarPorId(Guid id)
    {
        _usuarios.TryGetValue(id, out var usuario);

        return usuario;
    }

    public Usuario Atualizar(Guid id, AtualizarUsuarioDto dto)
    {
        ValidarNome(dto.Nome);
        ValidarEmail(dto.Email);

        var email = dto.Email.Trim();

        lock (_sync)
        {
            if (!_usuarios.TryGetValue(id, out var usuario))
            {
                throw new UsuarioNaoEncontradoException();
            }

            VerificarEmailDisponivel(email, id);

            usuario.Nome = dto.Nome.Trim();
            usuario.Email = email;
            usuario.Cargo = NormalizarCargo(dto.Cargo);
            usuario.AtualizadoEm = DateTime.UtcNow;

            return usuario;
        }
    }

    public Usuario? Desativar(Guid id)
    {
        lock (_sync)
        {
            if (!_usuarios.TryGetValue(id, out var usuario))
            {
                return null;
            }

            if (usuario.Ativo)
            {
                usuario.Ativo = false;
                usuario.AtualizadoEm = DateTime.UtcNow;
            }

            return usuario;
        }
    }

    private void VerificarEmailDisponivel(string email, Guid? idAtual)
    {
        if (_usuarios.Values.Any(usuario =>
                usuario.Id != idAtual &&
                string.Equals(usuario.Email, email, StringComparison.OrdinalIgnoreCase)))
        {
            throw new EmailDuplicadoException();
        }
    }

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new UsuarioValidationException("O nome é obrigatório.");
        }
    }

    private static void ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new UsuarioValidationException("O e-mail é obrigatório.");
        }

        try
        {
            var endereco = new MailAddress(email.Trim());

            if (!string.Equals(endereco.Address, email.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                throw new FormatException();
            }
        }
        catch (FormatException)
        {
            throw new UsuarioValidationException("O e-mail informado é inválido.");
        }
    }

    private static string? NormalizarCargo(string? cargo)
    {
        return string.IsNullOrWhiteSpace(cargo) ? null : cargo.Trim();
    }
}