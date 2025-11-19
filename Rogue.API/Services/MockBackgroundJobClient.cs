using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using System;

namespace Rogue.API.Services
{
    /// <summary>
    /// Mock implementation of IBackgroundJobClient for when Hangfire is disabled.
    /// This allows repositories to still inject IBackgroundJobClient without startup failures.
    /// All methods are no-ops (do nothing) since background jobs are disabled.
    /// </summary>
    public class MockBackgroundJobClient : IBackgroundJobClient
    {
        public bool ChangeState(string jobId, IState state, string expectedState)
        {
            // No-op: Background jobs disabled
            return false;
        }

        public string Create(Job job, IState state)
        {
            // No-op: Background jobs disabled
            return Guid.NewGuid().ToString(); // Return fake job ID
        }
    }
}
