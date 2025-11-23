using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GlobalNet2.DTOs;
using GlobalNet2.Models;
using GlobalNet2.Repositories;

namespace GlobalNet2.Services
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _repository;

        public UsuarioService(UsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CriarAsync(CriarUsuarioDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ArgumentException("Nome do usuario eh obrigatorio.", nameof(dto.Nome));

            var usuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                TotalEstrelas = Math.Max(0, dto.TotalEstrelas)
            };

            return await _repository.CriarUsuario(usuario);
        }

        public Task<IEnumerable<Usuario>> ListarAsync()
        {
            return _repository.ListarUsuarios();
        }

        public Task<bool> DeletarAsync(int id)
        {
            return _repository.DeletarUsuario(id);
        }
    }
}
