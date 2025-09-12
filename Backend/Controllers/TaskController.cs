using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using TaskApp.Data;
using TaskApp.Dtos;
using TaskApp.Extensions;
using TaskApp.Models;

namespace TaskApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class TasksController : ControllerBase
    {
        private readonly TaskApplicationContext _db;
        private readonly DbSet<TaskModel> _dbSet;
        private readonly ILogger<TasksController> _logger;
        public TasksController(TaskApplicationContext db, ILogger<TasksController> logger)
        {
            _db = db;
            _dbSet = _db.Set<TaskModel>();
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var tasks = await _dbSet.ToListAsync() ?? [];
                return Ok(tasks.SortModel().EntityToDtoCollectionMapper());
            }
            catch (Exception ex) { 
                return BadRequest(ex.Message);
            }
        }

        // READ ONE: GET /api/tasks/{id} 

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var task = await _dbSet.FindAsync(id);
                if ( task is not null )
                {
                    return Ok(task.EntityToDtoMapper());
                }
                return NotFound("User id is not found");
            }
            catch ( Exception ex )
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] TaskRequest dto)
        {
            try
            {
                if ( ModelState.IsValid)
                {
                    await _dbSet.AddAsync(dto.DtoToEntityObject());
                    await _db.SaveChangesAsync();
                    return Ok(dto);
                }
                throw new Exception("User invalid");
            }
            catch ( Exception ex )
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] TaskRequest dto)
        {
            try
            {
                if ( ModelState.IsValid )
                {
                    var entity = await _dbSet.FindAsync(id);
                    if (entity is not null)
                    {
                        dto.DtotoEntity(entity);
                        _db.Entry(entity).State = EntityState.Modified;
                        await _db.SaveChangesAsync();
                        return Ok(dto);
                    }
                    throw new Exception( "User not found... Cannot be updated" );
                }
                return NotFound($"User {id} not found");
            }
            catch ( Exception ex )
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([Required][FromRoute] int id)
        {
            try
            {
                var task = _dbSet.Where( i => i.Id == id ).FirstOrDefault();
                if ( task is not null )
                {
                    _dbSet.Remove( task );
                    await _db.SaveChangesAsync();
                    return Ok(task);
                }
                return NotFound( $"User {id} not found");
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }

        }
    }
}