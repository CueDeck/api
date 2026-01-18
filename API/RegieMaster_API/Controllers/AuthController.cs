//using Entities;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;

//namespace RegieMaster_API.Controllers
//{
//    [ApiController]
//    [Route("api/v{version:apiVersion}/auth")]
//    public class AuthController : ControllerBase
//    {
//        private readonly UserManager<UserEntity> _userManager;
//        private readonly SignInManager<UserEntity> _signInManager;

//        public AuthController(UserManager<UserEntity> userManager, SignInManager<UserEntity> signInManager)
//        {
//            _userManager = userManager;
//            _signInManager = signInManager;
//        }

//        [HttpPost("login")]
//        public async Task<IActionResult> Login([FromBody] LoginRequest request)
//        {
            
//            var user = await _userManager.FindByEmailAsync(request.Email);

//            if (user == null) return Unauthorized();

            
//            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

//            if (result.Succeeded)
//            {
                
//                var principal = await _signInManager.CreateUserPrincipalAsync(user);
//                return SignIn(principal, "Identity.BearerAndCookie");
                
//            }

//            return Unauthorized();
//        }

//        public class LoginRequest
//        {
//            public required string Email { get; set; }
//            public required string Password { get; set; }
//        }
//    }
//}
    

