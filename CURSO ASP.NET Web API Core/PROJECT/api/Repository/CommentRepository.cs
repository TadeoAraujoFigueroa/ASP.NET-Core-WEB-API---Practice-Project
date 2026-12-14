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
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDBContext _context;

        public CommentRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Comment> AddCommentAsync(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<Comment?> DeleteAsync(int id)
        {
            var existingComment = _context.Comments.Find(id);

            if(existingComment == null)
            {
                return null;
            }

            _context.Comments.Remove(existingComment);
            await _context.SaveChangesAsync();

            return existingComment;
        }

        public async Task<List<Comment>?> DeleteCommentByStockIdAsync(int stockId)
        {
            List<Comment> commentsToDelete = await _context.Comments.Where(c => c.StockId == stockId).ToListAsync();

            foreach(var comment in commentsToDelete)
            {
                _context.Comments.Remove(comment);
            }

            await _context.SaveChangesAsync();
            return commentsToDelete;
        }

        public async Task<List<Comment>> GetAllAsync()
        {
            return await _context.Comments.Include(u => u.AppUser).ToListAsync();
        }

        public async Task<Comment?> GetCommentByIdAsync(int id)
        {
            return await _context.Comments.Include(u => u.AppUser).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Comment?> UpdateCommentAsync(int id, Comment comment)
        {
            var existingComment = await _context.Comments.FindAsync(id);

            if(existingComment == null)
            {
                return null;
            }

            _context.Entry(existingComment).CurrentValues.SetValues(comment);
            await _context.SaveChangesAsync();

            return existingComment;
        }
    }
}