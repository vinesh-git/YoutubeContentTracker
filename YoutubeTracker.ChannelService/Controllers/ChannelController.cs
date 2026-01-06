using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using YoutubeTracker.ChannelService.Services.Channel;

namespace YoutubeTracker.ChannelService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ChannelController : ControllerBase
    {
        private readonly IChannelService _channelService;
        public ChannelController(IChannelService _channelService)
        {
            this._channelService = _channelService;
        }

        // GET: api/<ChannelController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _channelService.Get();
            return Ok(data);
        }

        // GET api/<ChannelController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _channelService.Get(id);
            return Ok(data);
        }

        // POST api/<ChannelController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] YoutubeTracker.ChannelService.Models.Channel channel)
        {
            var data = await _channelService.Post(channel);
            return Ok(data);
        }
    }
}
