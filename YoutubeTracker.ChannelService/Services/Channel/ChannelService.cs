using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using YoutubeTracker.ChannelService.Data;
using YoutubeTracker.ChannelService.Dtos;
using YoutubeTracker.ChannelService.Services.Mapper;

namespace YoutubeTracker.ChannelService.Services.Channel
{
    public class ChannelService : IChannelService
    {
        private readonly ApplicationDbContext DbContext;
        private readonly IDistributedCache _cache;
        private readonly IWebMapper<Models.Channel,ChannelDTO> _mapper;

        public ChannelService(ApplicationDbContext dbContext, IDistributedCache cache,IWebMapper<Models.Channel,ChannelDTO> mapper)
        {
            DbContext = dbContext;
            _cache = cache;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ChannelDTO>> Get()
        {
            string cacheKey = "channels";

            // 1. Try cache
            try
            {
                var cacheData = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cacheData))
                {
                    Console.WriteLine("Data retrieved from cache");
                    var cachedItems =
                        JsonSerializer.Deserialize<List<Models.Channel>>(cacheData);

                    return  cachedItems?.Select(_mapper.MapToDTO).ToList()!;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Cache unavailable: {ex.Message}");
            }

            // 2. Fallback to DB
            var dbItems = DbContext.Channels.ToList();

            // 3. Try setting cache (non-blocking)
            try
            {
                var serializedData = JsonSerializer.Serialize(dbItems);

                await _cache.SetStringAsync(
                    cacheKey,
                    serializedData,
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                    });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to set cache: {ex.Message}");
            }

            var data = dbItems.Select(_mapper.MapToDTO).ToList();
            return data;

        }

        public async Task<ChannelDTO> Get(int id)
        {
            string cacheKey = $"Channel-{id}";
            try
            {
                var data = await _cache.GetStringAsync(cacheKey);
                if (data != null)
                {
                    var cachedData = JsonSerializer.Deserialize<Models.Channel>(data);
                    return _mapper.MapToDTO(cachedData!);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Cache service is down",ex.Message);
            }
                        
            var channel = DbContext.Channels.FirstOrDefault(i => i.Id == id) ?? new();
            try
            {
                var dataToBeCached = JsonSerializer.Serialize<Models.Channel>(channel);
                await _cache.SetStringAsync(cacheKey, dataToBeCached, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(5) });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Cache service is down , unable to cache the data",ex.Message);
            }
            return _mapper.MapToDTO(channel);
        }

        public async Task<ChannelDTO> Post([FromBody] Models.Channel channel)
        {
            DbContext.Channels.Add(channel);
            await DbContext.SaveChangesAsync();
            return _mapper.MapToDTO(channel);
        }
    }
}
