using ASpynix.Web.Data;
using ASpynix.Web.Models.Entities;
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace ASpynix.Web.Repositories
{
    public class VentureRepository : IVentureRepository
    {
        private readonly DapperContext _context;

        public VentureRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Venture>> GetAllVenturesAsync()
        {
            var procedureName = "sp_GetVentures";

            using (var connection = _context.CreateCoreConnection())
            {
                var ventures = await connection.QueryAsync<Venture>(
                    procedureName,
                    commandType: CommandType.StoredProcedure
                );

                return ventures;
            }
        }
    }
}