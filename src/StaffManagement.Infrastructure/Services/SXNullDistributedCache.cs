using StaffManagement.Domain.Interfaces.Infras;

namespace StaffManagement.Infrastructure.Services;

public class SXNullDistributedCache : ISXDistributedCacheService
{
    public T Get<T>(string inputKey) => default;

    public Task<T> GetAsync<T>(string inputKey) => Task.FromResult(default(T));

    public void Remove(string key) { }

    public Task RemoveAsync(string inputKey) =>
        Task.CompletedTask;

    public void RemoveByPrefix(string prefix) { }

    public Task RemoveByPrefixAsync(string prefix) =>
        Task.CompletedTask;

    public void Set<T>(string inputKey, T value, string expirationKey) { }

    public void Set<T>(string inputKey, T value, TimeSpan expiration) { }

    public Task SetAsync<T>(string inputKey, T value, string expirationKey) => Task.CompletedTask;

    public Task SetAsync<T>(string inputKey, T value, TimeSpan expiration) => Task.CompletedTask;

    public string ToActionKey(string inputKey, params object[] args) => inputKey;
}
