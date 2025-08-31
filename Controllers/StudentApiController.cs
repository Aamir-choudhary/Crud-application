using CRUD_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;

namespace CRUD_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentApiController : ControllerBase
    {
        private readonly CodeFirstDBContext context;

        public StudentApiController(CodeFirstDBContext context)
        {
            this.context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetData()
        {
            var data = await context.Students.ToListAsync();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetData(int id)
        {
            var data = await context.Students.FirstOrDefaultAsync(x => x.Id == id);
            if (data == null)
            {
                return NotFound();
            }
            return Ok(data);
        }
        [HttpPost]
        public async Task<ActionResult<Student>> CreateData(Student std)
        {
                context.Students.AddAsync(std);
              
               await context.SaveChangesAsync();
                return Ok(std);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Student>>  UpdateData(int id,Student std)
        {
            if(id != std.Id) {  return BadRequest(); }
            context.Entry(std).State =  EntityState.Modified;
             //var data =  context.Students.Update(std);
            await context.SaveChangesAsync();
            return Ok(std);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<Student>> DeleteData(int id)
        {
            var data = await context.Students.FirstOrDefaultAsync(x => x.Id == id);
             context.Students.Remove(data);
            await context.SaveChangesAsync();
            return Ok();
        }

    }
}
