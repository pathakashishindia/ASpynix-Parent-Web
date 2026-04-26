using ASpynix.Web.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ASpynix.Web.Repositories
{
    public interface IVentureRepository
    {
        Task<IEnumerable<Venture>> GetAllVenturesAsync();
    }
}