using Microsoft.AspNetCore.Mvc;
using robot_controller_api.Models;

namespace robot_controller_api.Controllers
{
    [ApiController]
    [Route("api/maps")]
    public class MapsController : ControllerBase
    {
        private static List<Map> _maps = new List<Map>
        {
            new Map
            {
                Id = 1,
                Name = "MOON",
                Columns = 5,
                Rows = 5,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            }
        };

        /// <summary>
        /// Retrieves all maps.
        /// </summary>
        /// <returns>A list of maps.</returns>
        /// <remarks>
        /// Sample request:
        /// GET /api/maps
        /// </remarks>
        /// <response code="200">Returns all maps</response>
        [HttpGet]
        public IEnumerable<Map> GetAll()
        {
            return _maps;
        }

        /// <summary>
        /// Retrieves a map by its ID.
        /// </summary>
        /// <param name="id">The ID of the map.</param>
        /// <returns>A map object.</returns>
        /// <remarks>
        /// Sample request:
        /// GET /api/maps/1
        /// </remarks>
        /// <response code="200">Returns the map</response>
        /// <response code="404">If the map is not found</response>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var map = _maps.FirstOrDefault(x => x.Id == id);

            if (map == null)
                return NotFound();

            return Ok(map);
        }

        /// <summary>
        /// Creates a new map.
        /// </summary>
        /// <param name="newMap">A new map from the HTTP request.</param>
        /// <returns>The created map.</returns>
        /// <remarks>
        /// Sample request:
        /// POST /api/maps
        /// {
        ///   "name": "EARTH",
        ///   "columns": 10,
        ///   "rows": 10,
        ///   "description": "Test map"
        /// }
        /// </remarks>
        /// <response code="201">Returns the newly created map</response>
        /// <response code="400">If the input is invalid</response>
        [HttpPost]
        public IActionResult Add(Map newMap)
        {
            if (newMap == null)
                return BadRequest();

            newMap.Id = _maps.Count + 1;
            newMap.CreatedDate = DateTime.Now;
            newMap.ModifiedDate = DateTime.Now;

            _maps.Add(newMap);

            return CreatedAtAction(nameof(GetById), new { id = newMap.Id }, newMap);
        }

        /// <summary>
        /// Updates an existing map.
        /// </summary>
        /// <param name="id">The ID of the map.</param>
        /// <param name="updatedMap">Updated map data.</param>
        /// <remarks>
        /// Sample request:
        /// PUT /api/maps/1
        /// </remarks>
        /// <response code="204">Updated successfully</response>
        /// <response code="404">If the map is not found</response>
        [HttpPut("{id}")]
        public IActionResult Update(int id, Map updatedMap)
        {
            var map = _maps.FirstOrDefault(x => x.Id == id);

            if (map == null)
                return NotFound();

            map.Name = updatedMap.Name;
            map.Columns = updatedMap.Columns;
            map.Rows = updatedMap.Rows;
            map.Description = updatedMap.Description;
            map.ModifiedDate = DateTime.Now;

            return NoContent();
        }

        /// <summary>
        /// Deletes a map by ID.
        /// </summary>
        /// <param name="id">The ID of the map.</param>
        /// <remarks>
        /// Sample request:
        /// DELETE /api/maps/1
        /// </remarks>
        /// <response code="204">Deleted successfully</response>
        /// <response code="404">If the map is not found</response>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var map = _maps.FirstOrDefault(x => x.Id == id);

            if (map == null)
                return NotFound();

            _maps.Remove(map);

            return NoContent();
        }
    }
}