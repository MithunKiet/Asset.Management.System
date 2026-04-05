using AMS.Model.Dto.SignalR;
using AMS.Model.Response;
using AMS.Model.Settings;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;

namespace AMS.Service.Repository.SignalR
{
    public class UserPresenceService
    {
        private readonly ConcurrentDictionary<string, UserPresenceEntry> _onlineUsers = new();
        private readonly UserPresenceSettings _settings;

        public UserPresenceService(IOptions<UserPresenceSettings> settings)
        {
            _settings = settings.Value;
        }

        /// <summary>Registers a new connection for the user. Creates the user record if it does not exist.</summary>
        public void RegisterConnection(string userId, string userName, string connectionId)
        {
            _onlineUsers.AddOrUpdate(
                userId,
                _ => new UserPresenceEntry(userId, userName, connectionId),
                (_, existing) =>
                {
                    existing.AddConnection(connectionId);
                    existing.Touch();
                    return existing;
                });
        }

        /// <summary>Removes a specific connection. Removes the user entirely when their last connection closes.</summary>
        public void RemoveConnection(string userId, string connectionId)
        {
            if (!_onlineUsers.TryGetValue(userId, out var entry))
                return;

            entry.RemoveConnection(connectionId);

            if (!entry.HasConnections)
                _onlineUsers.TryRemove(userId, out _);
        }

        /// <summary>Force-removes a user and all their connections (e.g. explicit logout).</summary>
        public void RemoveUser(string userId)
        {
            _onlineUsers.TryRemove(userId, out _);
        }

        /// <summary>Refreshes the last-seen timestamp for a user on any hub interaction.</summary>
        public void UpdateActivity(string userId)
        {
            if (_onlineUsers.TryGetValue(userId, out var entry))
                entry.Touch();
        }

        /// <summary>Returns a safe, projected snapshot of all tracked users without mutating shared state.</summary>
        public Response<List<ActiveUserDto>> GetActiveUsers()
        {
            var now = DateTime.UtcNow;
            var onlineThreshold = _settings.OnlineThresholdSeconds;
            var idleThreshold = _settings.IdleTimeoutSeconds;

            var list = _onlineUsers.Values
                .Select(entry =>
                {
                    var diffSeconds = (now - entry.LastActivityTime).TotalSeconds;
                    return new ActiveUserDto
                    {
                        UserId = entry.UserId,
                        UserName = entry.UserName,
                        LastActivityTime = entry.LastActivityTime,
                        ConnectionCount = entry.ConnectionCount,
                        Status = diffSeconds < onlineThreshold
                            ? "online"
                            : diffSeconds < idleThreshold
                                ? "idle"
                                : "offline"
                    };
                })
                .OrderByDescending(x => x.LastActivityTime)
                .ToList();

            return new Response<List<ActiveUserDto>>(list, true, $"Active: {list.Count}");
        }

        /// <summary>Removes users who have no active connections or have exceeded the inactivity timeout.</summary>
        public void CleanInactiveUsers(TimeSpan timeout)
        {
            var now = DateTime.UtcNow;

            var staleKeys = _onlineUsers
                .Where(kvp => !kvp.Value.HasConnections || (now - kvp.Value.LastActivityTime) > timeout)
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var key in staleKeys)
                _onlineUsers.TryRemove(key, out _);
        }
    }

    /// <summary>Internal per-user state. Tracks multiple connections and last activity time in a thread-safe way.</summary>
    internal sealed class UserPresenceEntry
    {
        private readonly HashSet<string> _connectionIds = new();
        private readonly object _lock = new();
        private DateTime _lastActivityTime;

        public string UserId { get; }
        public string UserName { get; }

        public DateTime LastActivityTime
        {
            get { lock (_lock) { return _lastActivityTime; } }
        }

        public int ConnectionCount
        {
            get { lock (_lock) { return _connectionIds.Count; } }
        }

        public bool HasConnections
        {
            get { lock (_lock) { return _connectionIds.Count > 0; } }
        }

        public UserPresenceEntry(string userId, string userName, string connectionId)
        {
            UserId = userId;
            UserName = userName;
            _lastActivityTime = DateTime.UtcNow;
            _connectionIds.Add(connectionId);
        }

        public void AddConnection(string connectionId)
        {
            lock (_lock) { _connectionIds.Add(connectionId); }
        }

        public void RemoveConnection(string connectionId)
        {
            lock (_lock) { _connectionIds.Remove(connectionId); }
        }

        public void Touch()
        {
            lock (_lock) { _lastActivityTime = DateTime.UtcNow; }
        }
    }
}

