
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Cosmos;
using Microsoft.EntityFrameworkCore;
using RetroCollectionService.DataModels;

namespace RetroCollectionService.ApiService.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ComputerController : ControllerBase
    {
        public ComputerController(IHostEnvironment env, RetroCollectionDbContext context)
        {
            this.Context = context;
            this.env = env;

             context.Database.EnsureCreated();
        }

        private RetroCollectionDbContext Context { get; }
        private IHostEnvironment env { get; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Computer>>> ListComputers()
        {
            //https://learn.microsoft.com/en-us/ef/core/providers/cosmos/limitations
            //var computers =
            //     //await this.Context.Computers.AsNoTracking().Include(c => c.Cpu).ToListAsync();
            //     //await this.Context.Computers.Include(c => c.Cpu).ToListAsync();
            //     //await this.Context.Computers.Select( c => new { c, c.Cpu }).ToListAsync();
            //     await this.Context.Computers.AsNoTracking().ToListAsync();
            // https://learn.microsoft.com/en-us/ef/core/querying/single-split-queries
            //    //await this.Context.Computers.Include(c => c.Cpu).AsSplitQuery().ToListAsync();
            

            // // Explicit loading works, but Eager loading does not
            // // https://learn.microsoft.com/en-us/ef/core/querying/related-data/explicit
            // //var computer = await this.Context.Computers.Include(c => c.Cpu).SingleOrDefaultAsync(c => c.Id == Guid.Parse("63ce87a7-d9f8-4bfc-7e85-08dd70cddf7b"));
            // var computer = await this.Context.Computers.AsNoTracking().SingleOrDefaultAsync(c => c.Id == Guid.Parse("63ce87a7-d9f8-4bfc-7e85-08dd70cddf7b"));
            // await this.Context.Entry(computer).Reference(c => c.Cpu).LoadAsync();
            // var computers = new List<Computer>() { computer };


            var computers = new List<Computer>();
            // https://github.com/dotnet/efcore/issues/16920#issuecomment-547449668
            await foreach (var computer in this.Context.Computers.AsAsyncEnumerable())
            {
                var c = this.Context.Entry(computer);
                
                await c.Reference(c => c.Cpu).LoadAsync();
                await c.Reference(c => c.Motherboard).LoadAsync();
                await c.Collection(c => c.Ram).LoadAsync();
                await c.Collection(c => c.Drives).LoadAsync();
                await c.Collection(c => c.ExpansionCards).LoadAsync();

                computers.Add(computer);
            }

            return this.Ok(computers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Computer>> GetComputer([FromRoute] Guid id)
        {
            var computer = await this.Context.Computers.FirstOrDefaultAsync(c => c.Id == id);
            
            var c = this.Context.Entry(computer);
            await c.Reference(c => c.Cpu).LoadAsync();
            await c.Reference(c => c.Motherboard).LoadAsync();
            await c.Collection(c => c.Ram).LoadAsync();
            await c.Collection(c => c.Drives).LoadAsync();
            await c.Collection(c => c.ExpansionCards).LoadAsync();

            if (computer == null)
            {
                return this.NotFound();
            }

            return this.Ok(computer);
        }

        [HttpPost]
        public async Task<ActionResult<Computer>> CreateComputer([FromBody] Computer computer)
        {
            await this.Context.Computers.AddAsync(computer);
            await this.Context.SaveChangesAsync();

            //await this.Context.Cpus.AddAsync(new Cpu() { Speed = 300, SpeedType = SpeedTypes.MHz});
            //await this.Context.SaveChangesAsync();

            return this.Created($"{this.Request.Path.Value}/{computer.Id}", computer);
        }

        [HttpPost("photo")]
        public async Task<IActionResult> UploadPhotos([FromForm] IEnumerable<IFormFile> photos)
        {
            foreach (var photo in photos)
            {
                var untrustedFileName = photo.FileName;
                
                // todo validate size and other stuff
                var path = Path.Combine(env.ContentRootPath,
                            env.EnvironmentName, "unsafe_uploads", "foo.jpg");
                //await using FileStream fs = new( path, FileMode.Create);
                //using var ms = new MemoryStream();
                //await photo.CopyToAsync(fs);

            }

            return this.Ok();
        }
    }
}
