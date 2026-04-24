namespace ProjetoDto.Profile;

using AutoMapper;
using ProjetoDto.Models;

public class ProfileAutoMapper : Profile
{
    public ProfileAutoMapper()
    {
        CreateMap<UsuarioCriacaoDTO, UsuarioModel>();
        CreateMap<UsuarioModel, UsuarioListagemDTO>();
    }
}
