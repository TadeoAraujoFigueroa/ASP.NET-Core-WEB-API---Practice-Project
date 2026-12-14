using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly ApplicationDBContext _context;
        public PortfolioRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Portfolio> AddStockToPortfolioAsync(Portfolio portfolio)
        {
            await _context.Portfolios.AddAsync(portfolio);
            await _context.SaveChangesAsync();
            return portfolio;
        }

        public async Task<Portfolio?> DeletePortfolio(AppUser user, string symbol)
        {
            var portfolio = await _context.Portfolios
            .FirstOrDefaultAsync( p=> p.AppUserId == user.Id && 
            p.Stock.Symbol.ToLower() == symbol.ToLower());

            if(portfolio == null)
            {
                return null;
            }

            _context.Portfolios.Remove(portfolio);
            _context.SaveChanges();

            return portfolio;
        }

        public async Task<List<Stock>> GetUserPortfolioAsync(AppUser appUser)
        {
            return await _context.Portfolios
                .Where(u => u.AppUserId == appUser.Id)
                .Select(p => p.Stock)
                .ToListAsync();
                
        }
        
    }

    
}