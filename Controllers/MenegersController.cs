using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenegersController(IMenegerService menegerService) : ControllerBase
    {
        private readonly IMenegerService service = menegerService;

        [HttpGet]
        public async Task<List<Meneger>> GetMenegerAsync()
        {
            return await service.GetMenegersAsync();
        }

        [HttpPost]
        public async Task AddMenegerAsync(Meneger meneger)
        {
            await service.AddMenegerAsync(meneger);
        }

        [HttpDelete]
        public async Task DeletemenegerAsync(int id)
        {
            await service.DeleteMenegerAsync(id);
        }

        [HttpGet("{id:int}")]
        public async Task<Meneger> GetMenegerAsync(int id)
        {
            return await service.GetMenegerAsync(id);
        }

        [HttpPut]
        public async Task UpdateMenegerAsync(Meneger meneger)
        {
            await service.UpdateMenegerAsync(meneger);
        }

    }
}
