using ECommerce.Application.Contracts;
using ECommerce.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ECommerce.Application.Services
{
    public class CacheServices: ICacheServices
    {
        private readonly ICacheRepository _cacheRepository;

        public CacheServices(ICacheRepository cacheRepository)
        {
            _cacheRepository = cacheRepository;
        }

        public Task<string?> GetAsync(string cacheKey, CancellationToken ct = default)
        {
            return _cacheRepository.GetAsync(cacheKey, ct);
        }

        public Task SetAsync(string cacheKey, object cacheValue, TimeSpan timeToLive, CancellationToken ct = default)
        {
            var json = JsonSerializer.Serialize(cacheValue, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            return _cacheRepository.SetAsync(cacheKey, json, timeToLive, ct);
        }
    }
}
