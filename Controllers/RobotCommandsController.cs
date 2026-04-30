using Microsoft.AspNetCore.Mvc;
using robot_controller_api.Models;

namespace robot_controller_api.Controllers
{
    [ApiController]
    [Route("api/robot-commands")]
    public class RobotCommandsController : ControllerBase
    {
        private static List<RobotCommand> _commands = new List<RobotCommand>
        {
            new RobotCommand
            {
                Id = 1,
                Name = "MOVE",
                IsMoveCommand = true,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            }
        };

        /// <summary>
        /// Retrieves all robot commands.
        /// </summary>
        /// <returns>A list of robot commands.</returns>
        /// <remarks>
        /// Sample request:
        /// GET /api/robot-commands
        /// </remarks>
        /// <response code="200">Returns all robot commands</response>
        [HttpGet]
        public IEnumerable<RobotCommand> GetAll()
        {
            return _commands;
        }

        /// <summary>
        /// Retrieves a robot command by its ID.
        /// </summary>
        /// <param name="id">The ID of the robot command.</param>
        /// <returns>A robot command object.</returns>
        /// <remarks>
        /// Sample request:
        /// GET /api/robot-commands/1
        /// </remarks>
        /// <response code="200">Returns the robot command</response>
        /// <response code="404">If the command is not found</response>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var cmd = _commands.FirstOrDefault(x => x.Id == id);

            if (cmd == null)
                return NotFound();

            return Ok(cmd);
        }

        /// <summary>
        /// Creates a new robot command.
        /// </summary>
        /// <param name="newCommand">A new robot command from the HTTP request.</param>
        /// <returns>The created robot command.</returns>
        /// <remarks>
        /// Sample request:
        /// POST /api/robot-commands
        /// {
        ///   "name": "MOVE",
        ///   "isMoveCommand": true,
        ///   "description": "Move forward"
        /// }
        /// </remarks>
        /// <response code="201">Returns the newly created robot command</response>
        /// <response code="400">If the input is invalid</response>
        [HttpPost]
        public IActionResult Add(RobotCommand newCommand)
        {
            if (newCommand == null)
                return BadRequest();

            newCommand.Id = _commands.Count + 1;
            newCommand.CreatedDate = DateTime.Now;
            newCommand.ModifiedDate = DateTime.Now;

            _commands.Add(newCommand);

            return CreatedAtAction(nameof(GetById), new { id = newCommand.Id }, newCommand);
        }

        /// <summary>
        /// Updates an existing robot command.
        /// </summary>
        /// <param name="id">The ID of the robot command.</param>
        /// <param name="updatedCommand">Updated robot command data.</param>
        /// <remarks>
        /// Sample request:
        /// PUT /api/robot-commands/1
        /// </remarks>
        /// <response code="204">Updated successfully</response>
        /// <response code="404">If the command is not found</response>
        [HttpPut("{id}")]
        public IActionResult Update(int id, RobotCommand updatedCommand)
        {
            var cmd = _commands.FirstOrDefault(x => x.Id == id);

            if (cmd == null)
                return NotFound();

            cmd.Name = updatedCommand.Name;
            cmd.Description = updatedCommand.Description;
            cmd.IsMoveCommand = updatedCommand.IsMoveCommand;
            cmd.ModifiedDate = DateTime.Now;

            return NoContent();
        }

        /// <summary>
        /// Deletes a robot command by ID.
        /// </summary>
        /// <param name="id">The ID of the robot command.</param>
        /// <remarks>
        /// Sample request:
        /// DELETE /api/robot-commands/1
        /// </remarks>
        /// <response code="204">Deleted successfully</response>
        /// <response code="404">If the command is not found</response>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var cmd = _commands.FirstOrDefault(x => x.Id == id);

            if (cmd == null)
                return NotFound();

            _commands.Remove(cmd);

            return NoContent();
        }
    }
}