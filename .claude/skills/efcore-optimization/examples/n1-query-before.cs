// ❌ BEFORE: N+1 Query Anti-Pattern
// File: Rogue.API/Repository/JobTicketRepo.cs (BEFORE optimization)

using Microsoft.EntityFrameworkCore;
using Rogue.API.Data;
using Rogue.Common.Models;

namespace Rogue.API.Repository
{
    public class JobTicketRepo : IJobTicketRepo
    {
        private readonly RogueDbContext _context;

        public JobTicketRepo(RogueDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// ❌ N+1 PROBLEM: Loads job tickets, then loads project for each in separate queries
        /// </summary>
        public async Task<List<JobTicketWithProject>> GetActiveJobTicketsAsync()
        {
            // Query 1: Load all job tickets (100 rows)
            var jobTickets = await _context.JobTickets
                .Where(jt => jt.Status == "Active")
                .ToListAsync();

            var result = new List<JobTicketWithProject>();

            // Queries 2-101: Load project for EACH job ticket (N queries!)
            foreach (var ticket in jobTickets)
            {
                // ❌ LAZY LOADING: Separate database query per iteration
                var project = await _context.Projects
                    .FirstOrDefaultAsync(p => p.Id == ticket.ProjectId);

                result.Add(new JobTicketWithProject
                {
                    JobTicketNumber = ticket.JobTicketNumber,
                    ProjectName = project?.ProjectName ?? "Unknown",
                    Status = ticket.Status,
                    Total = ticket.Total
                });
            }

            return result;
        }

        /// <summary>
        /// ❌ ANOTHER N+1: Loading related entities in controller
        /// </summary>
        public async Task<JobTicket> GetByIdAsync(int id)
        {
            // Returns job ticket WITHOUT related entities
            return await _context.JobTickets.FindAsync(id);
        }
    }
}

public class JobTicketWithProject
{
    public string JobTicketNumber { get; set; }
    public string ProjectName { get; set; }
    public string Status { get; set; }
    public decimal Total { get; set; }
}

/*
PERFORMANCE PROBLEM:
- 100 job tickets = 101 database queries (1 + N pattern)
- Execution time: 2.5 seconds
- Database round trips: 101
- Network latency: 101 × 25ms = 2,525ms
- Total overhead: Massive!

SQL PROFILER OUTPUT:
SELECT * FROM JobTickets WHERE Status = 'Active'  -- Query 1
SELECT * FROM Projects WHERE Id = 1                -- Query 2
SELECT * FROM Projects WHERE Id = 2                -- Query 3
SELECT * FROM Projects WHERE Id = 3                -- Query 4
...
SELECT * FROM Projects WHERE Id = 100              -- Query 101
*/
