using Microsoft.EntityFrameworkCore;
using Core.IDal;
using Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Dal.RepositoryDal
{
    // ירושה מהאינטרפייס הספציפי שכולל כבר את ה-BuildingType
     public class MyBuildingTypeRepository : IRepository_BuildingType
    {
        private readonly ProtectedSpacesDB _context;

        // הזרקת ה-DbContext דרך הקונסטרקטור
        public MyBuildingTypeRepository(ProtectedSpacesDB context)
        {
            _context = context;
        }

        public Task AddAsync(BuildingType entity)
        {
            throw new NotImplementedException();
        }

        public Task DeleteByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<BuildingType>> GetAllAsync()
        {
            return  _context.BuildingTypes.ToListAsync();
        }

        public async Task<BuildingType> GetByIdAsync(int id)
        {
            return await _context.BuildingTypes.FindAsync(id);

        }

        public Task UpdateAsync(BuildingType entity)
        {
            throw new NotImplementedException();
        }
    }
}