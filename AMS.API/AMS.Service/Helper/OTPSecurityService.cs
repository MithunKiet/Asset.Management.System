using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Helper
{
    public class OTPSecurityService
    {
        private readonly IMemoryCache _cache;
        private const int MaxAttempts = 3;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);

        public OTPSecurityService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public bool IsLocked(string userId)
        {
            return _cache.TryGetValue(GetLockKey(userId), out _);
        }

        public void RegisterFailedAttempt(string userId)
        {
            var key = GetFailKey(userId);
            int attemptCount = _cache.GetOrCreate(key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return 0;
            });

            attemptCount++;

            if (attemptCount >= MaxAttempts)
            {
                // Lock user
                _cache.Set(GetLockKey(userId), true, LockoutDuration);
                _cache.Remove(key); // Reset failed attempts
            }
            else
            {
                _cache.Set(key, attemptCount, TimeSpan.FromMinutes(5));
            }
        }

        public void ClearLockout(string userId)
        {
            _cache.Remove(GetFailKey(userId));
            _cache.Remove(GetLockKey(userId));
        }

        private string GetFailKey(string userId) => $"otp_fail_{userId}";
        private string GetLockKey(string userId) => $"otp_lock_{userId}";
    }
}
