using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Walk.api.Data;
using WebApplication2.Models.Domain;

namespace Walk.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionController : ControllerBase
    {

        private readonly AppDbContext dbContext;
		public RegionController(AppDbContext dbContext) { 
            this.dbContext = dbContext;

		}
        [HttpGet]
        public IActionResult GetAll() {

			// Get data from database - Regions Table
			var regionsDomain = dbContext.Regions.ToList();

            var regionsDto = new List<Models.Dto.RegionDto>();
            foreach (var region in regionsDomain) {
                regionsDto.Add(new Models.Dto.RegionDto()
                {
                    RegionId = region.RegionId,
					RegionName = region.RegionName,
                    RegionCode = region.RegionCode,
                    RegionImageUrl = region.RegionImageUrl
                }
                    );

			}


			return Ok(regionsDomain);
		}
        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetById([FromRoute]Guid id)
        {
			//var region = dbContext.Regions.Find(id);

			// Get Region domain model from database 
			var regionsDomain = dbContext.Regions.FirstOrDefault(x => x.RegionId == id);

            if(regionsDomain == null)
            {
                return NotFound();
            }

			//mapping region domain model to region dto

            var regionDto = new Models.Dto.RegionDto()
            {
                RegionId = regionsDomain.RegionId,
                RegionName = regionsDomain.RegionName,
                RegionCode = regionsDomain.RegionCode,
                RegionImageUrl = regionsDomain.RegionImageUrl
            };

			return Ok(regionsDomain);
		}

    }
}
