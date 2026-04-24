using ProjetoDto.Models;

namespace ProjetoDto.Services.Usuario
{
    public interface IUsuarioInterface
    {

        List<UsuarioListagemDTO> CriarUsuario(UsuarioCriacaoDTO usuarioCriacaoDTO);
        List<UsuarioModel> ListarUsuarios();
    }
}
