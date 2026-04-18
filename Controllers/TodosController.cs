using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Backend.Services;
using System.Collections.Generic;
using System;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodosController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Todo>> Get()
        {
            return Ok(_todoService.GetAll());
        }

        [HttpPost]
        public ActionResult<Todo> Post([FromBody] TodoInput input)
        {
            if (string.IsNullOrWhiteSpace(input.Title))
            {
                return BadRequest("Title must not be empty");
            }

            try
            {
                var todo = _todoService.Add(input.Title);
                return CreatedAtAction(nameof(Get), new { id = todo.Id }, todo);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public ActionResult<Todo> Put(Guid id, [FromBody] Todo todo)
        {
            var updated = _todoService.Update(id, todo.Title, todo.Completed);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(Guid id)
        {
            if (_todoService.Delete(id)) return NoContent();
            return NotFound();
        }

        [HttpGet("verify")]
        public ActionResult<bool> Verify()
        {
            return Ok(_todoService.VerifyChain());
        }
    }

    public class TodoInput
    {
        public string Title { get; set; } = string.Empty;
    }
}
