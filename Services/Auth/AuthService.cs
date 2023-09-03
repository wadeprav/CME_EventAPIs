namespace CME.Services.Auth
{
    public class AuthService
    {
        private readonly UserRepository _userRepository;

        public AuthService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public bool AuthenticateUser(string userId, string password)
        {
            var user = _userRepository.GetUserById(userId);

            if (user != null && user.Password == password)
            {
                return true;
            }

            return false;
        }
    }

}
