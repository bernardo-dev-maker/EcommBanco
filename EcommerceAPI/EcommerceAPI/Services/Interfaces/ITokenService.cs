using EcommerceAPI.Models;

namespace EcommerceAPI.Services.Interfaces
{
    public interface ITokenService
    {
        string GerarToken(Usuarios usuarios);
    }
}
