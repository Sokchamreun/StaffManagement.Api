namespace StaffManagement.Domain.Interfaces.Infras;

public interface ISXDistributedCacheService
{
    string ToActionKey(string inputKey, params object[] args);
    T Get<T>(string inputKey);
    Task<T> GetAsync<T>(string inputKey);
    Task SetAsync<T>(string inputKey, T value, string expirationKey);
    void Set<T>(string inputKey, T value, string expirationKey);
    Task SetAsync<T>(string inputKey, T value, TimeSpan expiration);
    void Set<T>(string inputKey, T value, TimeSpan expiration);
    Task RemoveAsync(string inputKey);
    void Remove(string inputKey);
    void RemoveByPrefix(string prefix);
    Task RemoveByPrefixAsync(string prefix);
}