using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos;
using api.Helpers;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDBContext _context;

        public StockRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Stock>> GetAllAsync(QueryObject query)
        {
            var stocksQuery = _context.Stocks.AsQueryable();

            if(!string.IsNullOrEmpty(query.Symbol))
            {
                stocksQuery = stocksQuery.Where(s => s.Symbol.Contains(query.Symbol));
            }
            if(!string.IsNullOrEmpty(query.CompanyName))
            {
                stocksQuery = stocksQuery.Where(s => s.CompanyName.Contains(query.CompanyName));
            }

            if(!string.IsNullOrEmpty(query.SortBy))
            {
                switch(query.SortBy.ToLower())
                {
                    case "symbol":
                        stocksQuery = query.IsDescending == true ? stocksQuery.OrderByDescending(s => s.Symbol) : stocksQuery.OrderBy(s => s.Symbol);
                        break;
                    case "companyname":
                        stocksQuery = query.IsDescending == true ? stocksQuery.OrderByDescending(s => s.CompanyName) : stocksQuery.OrderBy(s => s.CompanyName);
                        break;
                    case "purchase":
                        stocksQuery = query.IsDescending == true ? stocksQuery.OrderByDescending(s => s.Purchase) : stocksQuery.OrderBy(s => s.Purchase);
                        break;
                    case "lastdiv": 
                        stocksQuery = query.IsDescending == true ? stocksQuery.OrderByDescending(s => s.LastDiv) : stocksQuery.OrderBy(s => s.LastDiv);
                        break;
                    case "industry":
                        stocksQuery = query.IsDescending == true ? stocksQuery.OrderByDescending(s => s.Industry) : stocksQuery.OrderBy(s => s.Industry);
                        break;
                    case "marketcap":
                        stocksQuery = query.IsDescending == true ? stocksQuery.OrderByDescending(s => s.MarketCap) : stocksQuery.OrderBy(s => s.MarketCap);
                        break;
                    default:
                        break;
                }
            }

            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            //Pagination
            return await stocksQuery.Skip(skipNumber).Take(query.PageSize).Include(s => s.Comments).ThenInclude(a => a.AppUser).ToListAsync();
        }

        public async Task<Stock?> GetByIdAsync(int id)
        {
            return await _context.Stocks.Include(s => s.Comments).ThenInclude(a => a.AppUser).FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Stock> CreateAsync(Stock stock)
        {
            await _context.Stocks.AddAsync(stock);
            await _context.SaveChangesAsync();
            return stock;
        }

        public async Task<Stock?> UpdateAsync(int id, UpdateStockDto stock)
        {
            var existingStock = await _context.Stocks.FindAsync(id);
            if (existingStock == null)
            {
                return null;
            }

            existingStock.Symbol = stock.Symbol;
            existingStock.Purchase = stock.Purchase;
            existingStock.LastDiv = stock.LastDiv;
            existingStock.Industry = stock.Industry;
            existingStock.MarketCap = stock.MarketCap;

            await _context.SaveChangesAsync();
            return existingStock;
        }

        public async Task<Stock?> DeleteAsync(int id)
        {
            var stock = await _context.Stocks.FindAsync(id);
            if (stock == null)
            {
                return null;
            }

            _context.Stocks.Remove(stock);
            await _context.SaveChangesAsync();
            return stock;
        }

        public async Task<bool> StockExistsAsync(int id)
        {
            return await _context.Stocks.AnyAsync(s => s.Id == id);
        }

        public async Task<Stock?> GetBySymbolAsync(string symbol)
        {
            return await _context.Stocks.FirstOrDefaultAsync(s => s.Symbol == symbol);
        }
    }
}