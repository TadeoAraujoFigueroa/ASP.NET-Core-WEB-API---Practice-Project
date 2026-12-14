using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Interfaces
{
    public interface ICommentRepository
    {
        Task<List<Comment>> GetAllAsync();

        Task<Comment?> GetCommentByIdAsync(int id);

        Task<Comment> AddCommentAsync(Comment comment);

        Task<Comment?> UpdateCommentAsync(int id, Comment comment);

        Task<Comment?> DeleteAsync(int id);

        Task<List<Comment>?> DeleteCommentByStockIdAsync(int stockId);

    }
}