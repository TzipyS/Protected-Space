using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Core.Dto.BuildingTypes;


namespace SearchProtectedSpace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingTypeController : ControllerBase
    {
        Core.IBll.IBuildingTypeService b;
        IMapper mapper;
        public BuildingTypeController(Core.IBll.IBuildingTypeService b,IMapper mapper)
        {
            this.b = b;
            this.mapper = mapper;
        }
        [HttpGet]   
        public async Task<IActionResult> GetAll()
        {
            var res = await b.GetAllAsync();
            return Ok(mapper.Map<List<BuildingTypeDto>>(res));
        }
         [HttpGet("{id}")]
         public async Task<IActionResult> GetById(int id)
        {
            var res = await b.GetByIdAsync(id);
            if (res == null)
                return NotFound();
            return Ok(res);
        }
    }
}
