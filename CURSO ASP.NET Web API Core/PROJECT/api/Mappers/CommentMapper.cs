using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Models;

namespace api.Mappers
{
    public static class CommentMapper
    {
        public static CommentDto ToDto(this Comment comment)
        {
            return new CommentDto
            {
                Id = comment.Id,
                Title = comment.Title,
                Content = comment.Content,
                CreatedOn = comment.CreatedOn,
                StockId = comment.StockId,
                CreatedBy = comment.AppUser?.UserName
            };
        }

        public static Comment ToModel(this CreateCommentDto commentDto, int stockId)
        {
            return new Comment
            {
             
                Title = commentDto.Title,
                Content = commentDto.Content,
                StockId = stockId
              
            };
        }

        public static Comment ToModelUpdate(this UpdateCommentDto updateDto, int id)
        {
            return new Comment
            {
                Id = id,
                Title = updateDto.Title,
                Content = updateDto.Content
            };
        }
    }
}