using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using YoutubeTracker.API.Data;
using YoutubeTracker.API.Dtos;
using YoutubeTracker.API.Services.Mapper;

namespace YoutubeTracker.API.Services.Video
{
    public class VideoService : IVideoService
    {
        private readonly ApplicationDbContext DbContext;
        private readonly IDistributedCache _cache;
        private readonly IWebMapper<Models.Video, VideoDTO> _mapper;

        public VideoService(ApplicationDbContext database, IDistributedCache cache,IWebMapper<Models.Video,VideoDTO> mapper)
        {
            DbContext = database;
            _cache = cache;
            _mapper = mapper;
        }

        public async Task<IEnumerable<VideoDTO>> Get()
        {
            string cacheKey = "videos";

            // 1. Try cache
            try
            {
                var cacheData = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cacheData))
                {
                    Console.WriteLine("Data retrieved from cache");
                    var cachedItems =
                        JsonSerializer.Deserialize<List<Models.Video>>(cacheData);

                    return cachedItems?.Select(_mapper.MapToDTO).ToList()!;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Cache unavailable: {ex.Message}");
            }

            // 2. Fallback to DB
            var dbItems = DbContext.Videos.ToList();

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

        public async Task<VideoDTO> Get(int id)
        {
            string cacheKey = $"Video-{id}";
            try
            {
                var data = await _cache.GetStringAsync(cacheKey);
                if (data != null)
                {
                    var cachedData = JsonSerializer.Deserialize<Models.Video>(data);
                    return _mapper.MapToDTO(cachedData!);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Cache service is down", ex.Message);
            }

            var video = DbContext.Videos.FirstOrDefault(i => i.Id == id) ?? new();
            try
            {
                var dataToBeCached = JsonSerializer.Serialize<Models.Video>(video);
                await _cache.SetStringAsync(cacheKey, dataToBeCached, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.UtcNow.AddMinutes(5) });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Cache service is down , unable to cache the data", ex.Message);
            }
            return _mapper.MapToDTO(video);
        }

        public async Task<VideoDTO> Post(VideoDTO video)
        {
            await _cache.RemoveAsync("videos");
            DbContext.Videos.Add(_mapper.MapToResponse(video));
            await DbContext.SaveChangesAsync();
            return video;
        }
    }
}
