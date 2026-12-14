using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Extensions;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/comment")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _repo;
        private readonly IStockRepository _stockRepo;

        private readonly UserManager<AppUser> _userManager;

        public CommentController(ICommentRepository repo, 
        IStockRepository stockRepo, UserManager<AppUser> userManager)
        {
            _repo = repo;
            _stockRepo = stockRepo;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<ActionResult<List<CommentDto>>> GetAll()
        {
            var comments = await _repo.GetAllAsync();
            var commentDtos = comments.Select(c => c.ToDto());
            return Ok(commentDtos);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<ActionResult<CommentDto>> GetComment(int id)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var comment = await _repo.GetCommentByIdAsync(id);
            if (comment == null)
            {
                return NotFound();
            }
            return Ok(comment.ToDto());
        }

        [HttpPost]
        [Route("{idStock:int}")]
        public async Task<ActionResult<CommentDto>> CreateComment(int idStock, CreateCommentDto commentDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if(!await _stockRepo.StockExistsAsync(idStock))
            {
                return BadRequest($"Stock with id {idStock} not found.");
            }
            var comment = commentDto.ToModel(idStock);
            
            var userName = User.GetUsername();
            var user = await _userManager.FindByNameAsync(userName);

            comment.AppUserId = user!.Id;


            await _repo.AddCommentAsync(comment);

            return CreatedAtAction(nameof(GetComment), new { id = comment.Id }, comment.ToDto());
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<ActionResult<CommentDto>> UpdateComment([FromRoute] int id, [FromBody] UpdateCommentDto commentDto)
        
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var existingComment = await _repo.UpdateCommentAsync(id, commentDto.ToModelUpdate(id));

            if (existingComment == null)
            {
                return NotFound("Comment not found");
            }

            return Ok(existingComment.ToDto());
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<ActionResult> DeleteComment([FromRoute] int id)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingComment = await _repo.DeleteAsync(id);
            if (existingComment == null)
            {
                return NotFound("Comment not found");
            }
            return NoContent();
        }
    }
}