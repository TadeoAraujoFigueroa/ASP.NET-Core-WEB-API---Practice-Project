using System;
using System.Collections.Generic;
using System.Linq;
using api.Extensions;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace api.Controllers
{
    [Route("api/portfolio")]
    [ApiController]

    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IStockRepository _stockRepo;
        private readonly IPortfolioRepository _portfolioRepo;

        public PortfolioController(UserManager<AppUser> userManager,   
        IStockRepository stockRepo, IPortfolioRepository portfolioRepo)
        {
            _userManager = userManager;
            _stockRepo = stockRepo;
            _portfolioRepo = portfolioRepo;
        }

        [HttpGet]
        [Authorize]

        public async Task<IActionResult> GetUserPortfolio()
        {
            var userName = User.GetUsername();

            var user =  await _userManager.FindByNameAsync(userName);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var portfolio = await _portfolioRepo.GetUserPortfolioAsync(user);


            return Ok(portfolio);

        }
        [HttpPost]
        public async Task<IActionResult> AddPortfolio(string symbol)
        {
            var userName = User.GetUsername();

            var user = await _userManager.FindByNameAsync(userName);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var stock = await _stockRepo.GetBySymbolAsync(symbol);

            if (stock == null)
            {
                return NotFound("Stock not found.");
            }

            // Add stock to user's portfolio
            // Implementation for adding stock to portfolio goes here

         

            var userRepo = await _portfolioRepo.GetUserPortfolioAsync(user);

            if(userRepo.Any(s => s.Symbol.ToLower() == stock.Symbol.ToLower()))
            {
                return BadRequest("Stock already exists in the portfolio.");
            }

               var portfolio = new Portfolio
            {
                AppUserId = user.Id,
                StockId = stock.Id
            };

            await _portfolioRepo.AddStockToPortfolioAsync(portfolio);

            if(portfolio == null)
            {
                return StatusCode(500,  "Failed to add stock to portfolio.");
            }

            return Ok(portfolio);
        }

        [HttpDelete]

        public async Task<IActionResult> DeletePortfolio(string symbol)
        {
            var userName = User.GetUsername();

            var user = await _userManager.FindByNameAsync(userName);

            if (user == null)
            {
                return NotFound("User not found.");
            }
            // is this the most efficient way to check if the stock exists?
            var userPortfolio = await _portfolioRepo.GetUserPortfolioAsync(user);

            if(userPortfolio.Where(s => s.Symbol.ToLower() == symbol.ToLower()).ToList().Count() == 0)
            {
                return NotFound("Stock not found in the portfolio.");
            }
            var deletedPortfolio = await _portfolioRepo.DeletePortfolio(user, symbol);

            if (deletedPortfolio == null)
            {
                return NotFound("Stock not found in the portfolio.");
            }

            return Ok(deletedPortfolio);
        }

    }
}