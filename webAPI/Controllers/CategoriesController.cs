using Microsoft.AspNetCore.Mvc;
using Service;
using Entity;
using AutoMapper;
using DTO;
namespace webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService, IMapper mapper)
        {
            this._categoryService = categoryService;
            this.mapper = mapper;
        }
        // GET: api/<CategoriesController>
        [HttpGet]
        public async Task<IEnumerable<categoryDto>> Get()
        {
            IEnumerable<Category> categories = await _categoryService.GetAllCategories();
            return mapper.Map<IEnumerable<categoryDto>>(categories);
        }

        // GET api/<CategoriesController>/5
        [HttpGet("{id}")]
        //The assignment asks all controller methods to use async/await: return Task<...> (this one is still the template code)
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CategoriesController>
        [HttpPost]
        //The assignment asks all controller methods to use async/await: return Task or Task<IActionResult>
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<CategoriesController>/5
        [HttpPut("{id}")]
        //The assignment asks all controller methods to use async/await: return Task<IActionResult>
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CategoriesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
