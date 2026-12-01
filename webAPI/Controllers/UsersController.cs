using Microsoft.AspNetCore.Mvc;

using Services;
using Entity;
using Service;
using DTO;
using AutoMapper;
namespace webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _usersService;
        ILogger<UsersController> _logger;
        private readonly IMapper _mapper;
        public UsersController(IUserService usersService, ILogger<UsersController> _logger, IMapper _mapper)
        {
            _usersService = usersService;
            this._logger = _logger;
            this._mapper = _mapper;
        }

        // GET: api/<UsersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            User user = await _usersService.GetUserById(id);

            if (user == null)
                return NotFound();
            UserDto userDto = _mapper.Map<UserDto>(user);
            return Ok(userDto);
        }

        // POST api/<UsersController>
        [HttpPost]
        //Why does registration fail with validation errors for FirstName, LastName and Email? The assignment asks POST to create the user, so check what the request body sends and how it is mapped
        public async Task<ActionResult<UserDto>> Post([FromBody] UserRegisterDto userDto)
        {
            User added = await _usersService.AddUser(_mapper.Map<User>(userDto));

            if (added == null)
                return BadRequest();

            UserDto result = _mapper.Map<UserDto>(added);

            return CreatedAtAction(nameof(Get), new { id = added.Id }, result);
        }


        // POST api/User/login
        [HttpPost("login")]
        public async Task<ActionResult<User>> Post([FromBody] UserLoginDto loginUserDto)
        {
            User login = await _usersService.Login(_mapper.Map<UserLogIn>(loginUserDto));
            //Why does login fail with a validation error for Email? Also, the assignment asks a wrong login to return 204 NoContent, not Unauthorized
            if (login == null) return Unauthorized();
            _logger.LogInformation("user login BF");
            UserDto loginDto = _mapper.Map<UserDto>(login);
            return Ok(loginDto);
        }

        [HttpPost("password")]
        public IActionResult Post([FromBody] string password)
        {
            return Ok(_usersService.ValidatePassword(password));
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<UserDto>> Put(int id, [FromBody] UserDto userDto)
        {
            User user = _mapper.Map<User>(userDto);

            User update = await _usersService.UpdateUser(id, user);

            if (update == null)
                return BadRequest();

            UserDto result = _mapper.Map<UserDto>(update);

            return Ok(result);
        }

        // DELETE api/<UsersController>/5
        [HttpDelete]
        public void Delete(int id)
        {
        }
    }
}
