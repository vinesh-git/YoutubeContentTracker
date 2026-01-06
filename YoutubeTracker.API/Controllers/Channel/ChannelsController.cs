using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using ChannelModel = YoutubeTracker.API.Models.Channel;
using YoutubeTracker.API.Data;
using Microsoft.AspNetCore.Authorization;
using YoutubeTracker.API.Services.Channel;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace YoutubeTracker.API.Controllers.Channel
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChannelsController : ControllerBase
    {
        private readonly IChannelService _channelService;
        public ChannelsController(IChannelService _channelService)
        {
            this._channelService = _channelService;
        }

        // GET: api/<ChannelController>
        [HttpGet]
        [Authorize]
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
        public async Task<IActionResult> Post([FromBody] YoutubeTracker.API.Models.Channel channel)
        {
            var data = await _channelService.Post(channel);
            return Ok(data);
        }

    }
}
