using System.Collections.Generic;
using System.Threading.Tasks;
using LaBravaService.Models;
using LaBravaService.Interfaces;

namespace LaBravaService.Services
{
    public interface IReclamoService : IGenericService<Reclamo>
    {
        Task<List<Reclamo>?> GetByUsuarioAsync(int idUsuario);
    }
}