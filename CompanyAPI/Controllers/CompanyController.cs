using CompanyAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly CompanyDbContext context;

        public CompanyController(CompanyDbContext Context)
        {
            this.context = Context;
        }


        [HttpGet]

        public async Task<ActionResult<List<CompanyMaster>>> GetCompanys()
        {
            var data = await context.CompanyMasters.ToListAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CompanyMaster>>GetCompanys(int id)
        {
            var companys = await context.CompanyMasters.FindAsync();
            if (companys == null)
            { 
                return NotFound();
            }

            return Ok(companys);
        }

        [HttpPost]
        public async Task<ActionResult<CompanyMaster>> CreateCompanys(CompanyMaster comp)
        {
            await context.CompanyMasters.AddAsync(comp);
            await context.SaveChangesAsync();
            return Ok(comp);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<CompanyMaster>> UpdateCompanys(int id, CompanyMaster comp)
        {
            if (id != comp.CompanyId)
            {
                return BadRequest();
            }
            context.Entry(comp).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok(comp);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<CompanyMaster>> DeleteCompanys(int id)
        {
            var comp = await context.CompanyMasters.FindAsync(id);
            if (comp == null)
            {
                return NotFound();
            }
            context.CompanyMasters.Remove(comp);
            await context.SaveChangesAsync();
            return Ok();
        }

    }


}
