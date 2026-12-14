using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos;
using api.Helpers;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [Route("api/stock")]
    [ApiController]
    public class StockController : ControllerBase
    {
     
        private readonly IStockRepository _repo;
        private readonly ICommentRepository _repoComment;

        public StockController(IStockRepository repo, ICommentRepository repoComment)
        {  
            _repo = repo;
            _repoComment = repoComment;
        }

        [HttpGet]

        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            //para una mayor optimización, podriamos establecer el .Select primero
            //para afectar al objeto IQueryable en si mismo y posteriormente realizar la 
            //petición en la BD para evitar traer columnas que luego ignoraremos,
            //aprovechando las propiedades de la ejecución diferida de LINQ, pero para este ejemplo no es necesario
            var stocks = await _repo.GetAllAsync(query);
            var stocksDto = stocks.Select(stock => stock.ToStockDto());

            return Ok(stocksDto);
        }

        [HttpGet("{id:int}")]
        
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var stock = await _repo.GetByIdAsync(id);
            if (stock == null)
            {
                return NotFound();
            }
            return Ok(stock);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStockRequestDto stockDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var stockModel = stockDto.ToStockModel();
            await _repo.CreateAsync(stockModel);

            return CreatedAtAction(nameof(GetById), new { id = stockModel.Id }, stockModel.ToStockDto());
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateStockDto stockDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var stockModel = await _repo.UpdateAsync(id, stockDto);
            if (stockModel == null)
            {
                return NotFound();
            }
            return Ok(stockModel.ToStockDto());
        }

        [HttpDelete]
        [Route("{id:int}")]

        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if(await _repo.StockExistsAsync(id))
            {
                //Eliminamos primero los comentarios asociados a la acción de eliminar el stock, para evitar errores de integridad referencial
                //Podría realizarse mediante el mecanismo OnDelete Cascade de la BD, pero para este ejemplo lo haremos manualmente
                await _repoComment.DeleteCommentByStockIdAsync(id);
            }

            var stockModel = await _repo.DeleteAsync(id);

            if (stockModel == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}