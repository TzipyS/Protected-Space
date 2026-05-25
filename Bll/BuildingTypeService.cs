using Core.Models;

namespace Bll
{
    public class BuildingTypeService : Core.IBll.IBuildingTypeService
    {
        private readonly Core.IDal.IRepository_BuildingType b;

        public BuildingTypeService(Core.IDal.IRepository_BuildingType b)
        {
            this.b = b; 
        }
        public Task AddAsync(BuildingType entity)
        {
            throw new NotImplementedException();
        }

        public Task DeleteByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<BuildingType>> GetAllAsync()
        {
            return await b.GetAllAsync();
        }

        public Task<BuildingType> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(BuildingType entity)
        {
            throw new NotImplementedException();
        }
    }
}
