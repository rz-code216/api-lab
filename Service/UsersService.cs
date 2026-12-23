using DTO;
using Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Repositories;
using AutoMapper;
namespace Services
{
    public class UsersService : IUserService
    {
        private readonly IMapper _mapper;
        private readonly IUsersRepository repository;
        private readonly IConfiguration configuration;
        //The mapper parameter isn't saved in _mapper: is IMapper needed in this service?
        public UsersService(IUsersRepository repository, IConfiguration configuration, IMapper mapper)
        {
            this.repository = repository;
            this.configuration = configuration;
        }
        public async Task<User> GetUserById(int id)
        {
            User user = await repository.GetUserById(id);
            if (user == null)
                return null;
            return user;
        }
        public async Task<User> AddUser(User user)
        {
            if (ValidatePassword(user.Password) >= this.configuration.GetValue<int>("PasswordStrengthRequired",3))
                return await repository.AddUser(user);
            return null;
        }

        public async Task<User> Login(UserLogIn loginUser)
        {
            User user = await repository.GetUserByEmailAndPassword(loginUser);
            if (user == null)
                return null;
            return user;
        }
        public async Task<User> UpdateUser(int id, User user)
        {
            //Why is the required strength written here as the number 3? AddUser reads it from the configuration (PasswordStrengthRequired): do the same here
            if (ValidatePassword(user.Password) < 3)
                return null;
            return await repository.UpdateUser(id, user);
        }

        public int ValidatePassword(string password)
        {
            int result = Zxcvbn.Core.EvaluatePassword(password).Score;
            return result;
        }
    }
}