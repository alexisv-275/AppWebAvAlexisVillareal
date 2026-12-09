using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    public class SongController : ApiController
    {
        private readonly SongRepository repository = new SongRepository();

        public List<Song> Get()
        {
            return repository.GetSongs();
        }

        public IHttpActionResult Get(int id)
        {
            Song song = repository.GetSongById(id);
            if (song == null)
                return NotFound();
            return Ok(song);
        }

        public IHttpActionResult Post([FromBody] Song song)
        {
            if (song == null)
                return BadRequest("Envía los datos de la canción.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (String.IsNullOrWhiteSpace(song.Name) || String.IsNullOrWhiteSpace(song.Path))
                return BadRequest("El nombre y la ruta son obligatorios.");
            song.Id = repository.AddSong(song);
            return CreatedAtRoute("DefaultApi", new { controller = "Song", id = song.Id }, song);
        }

        public IHttpActionResult Put(int id, [FromBody] Song song)
        {
            if (song == null)
                return BadRequest("Envía los datos de la canción.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (id != song.Id || String.IsNullOrWhiteSpace(song.Name) || String.IsNullOrWhiteSpace(song.Path))
                return BadRequest("El ID debe coincidir con la URL y el nombre y la ruta son obligatorios.");
            if (repository.UpdateSong(song) == 0)
                return NotFound();
            return StatusCode(HttpStatusCode.NoContent);
        }

        public IHttpActionResult Delete(int id)
        {
            if (repository.DeleteSong(id) == 0)
                return NotFound();
            return Ok();
        }
    }
}