using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using YoutubeTracker.VideoService.Dtos;
using YoutubeTracker.VideoService.Services.Video;

namespace YoutubeTracker.VideoService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VideosController : ControllerBase
    {
        private readonly IVideoService _videoService;
        public VideosController(IVideoService _videoService)
        {
            this._videoService = _videoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _videoService.Get();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] VideoDTO videoObj)
        {
            var obj = await _videoService.Post(videoObj);
            return Ok(obj);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _videoService.Get(id);
            return Ok(data);
        }
    }
}
