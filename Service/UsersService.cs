using DTO;
using Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Repositories;
using AutoMapper;
namespace Services
{
    //The ILogger is not injected here: where is the log message for the user login? The assignment asks to inject ILogger in the constructor and write a log message when a user logs in
    public class UsersService : IUserService
    {
        private readonly IMapper _mapper;
        private readonly IUsersRepository repository;
        private readonly IConfiguration configuration;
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
            //The assignment asks to keep the password strength parameter in appsettings and read it with IConfiguration, not to write it in the code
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