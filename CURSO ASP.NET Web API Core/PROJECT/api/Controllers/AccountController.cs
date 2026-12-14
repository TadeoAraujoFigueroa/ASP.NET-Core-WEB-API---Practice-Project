using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Account;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
     [Route("api/account")]
     [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;

        //comprobar existencia de usuarios mediante la contraseña
        private readonly SignInManager<AppUser> _signinManager;
        private readonly ITokenService _tokenService;        
        public AccountController(UserManager<AppUser> userManager,
         ITokenService tokenService, SignInManager<AppUser> signinManager)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _signinManager = signinManager;
        }

       [HttpPost("login")] 

        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if(!ModelState.IsValid)
                    return BadRequest(ModelState);
            
            var userFound = await _userManager.Users.FirstOrDefaultAsync(x => x.Email == loginDto.Email);
            
            if(userFound == null)
            {
                return Unauthorized("Invalid Email!");
            }

            var result = await _signinManager.CheckPasswordSignInAsync(userFound, loginDto.Password!, false);
            if (!result.Succeeded)
            {
                return Unauthorized("Invalid Email and/or Password!");
            }

            return Ok(new NewUserDto
            {
                Email = userFound.Email,
                UserName = userFound.UserName,
                Token = _tokenService.CreateToken(userFound)
            });
        }   
       [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegistryDto registerDto)
        {
            try
            {
                if(!ModelState.IsValid)
                    return BadRequest(ModelState);
                    
                var appUser = new AppUser
                {
                    UserName = registerDto.Username,
                    Email = registerDto.Email
                };

                var createdUser = await _userManager.CreateAsync(appUser, registerDto.Password!);

                if(createdUser.Succeeded)
                {
                    var roleResult = await _userManager.AddToRoleAsync(appUser, "User");
                    if (roleResult.Succeeded)
                    {
                        return Ok(
                            new NewUserDto
                            {
                                UserName = appUser.UserName,
                                Email = appUser.Email,
                                Token = _tokenService.CreateToken(appUser)
                            }
                        );
                    }
                    else
                    {
                        return StatusCode(500, roleResult.Errors);
                    }
                }
                else
                {
                    return StatusCode(500, createdUser.Errors);

                }
                
                
            }
            catch
            {
                return BadRequest();
            }
            
        }
    }
}