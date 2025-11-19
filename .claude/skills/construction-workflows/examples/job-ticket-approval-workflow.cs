using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Rogue.API.Models;
using Rogue.API.Repository;

namespace Rogue.API.Services.Examples
{
    /// <summary>
    /// Demonstrates complete job ticket approval workflow with state machine pattern
    /// for SoloManager construction management system.
    ///
    /// Business Rules:
    /// - Job tickets < $5,000: Auto-approved
    /// - Job tickets $5,000 - $24,999: Manager approval required
    /// - Job tickets >= $25,000: Executive approval required
    /// - Equipment must be available for approval
    /// - Budget validation required at each transition
    /// - Audit trail maintained for compliance
    /// </summary>
    public class JobTicketApprovalService
    {
        private readonly IJobTicketRepo _jobTicketRepo;
        private readonly IProjectRepo _projectRepo;
        private readonly IEquipmentRepo _equipmentRepo;
        private readonly IApprovalHistoryRepo _approvalHistoryRepo;
        private readonly ILogger<JobTicketApprovalService> _logger;

        // Budget thresholds (construction industry standards)
        private const decimal AUTO_APPROVE_THRESHOLD = 5000.00m;
        private const decimal MANAGER_APPROVAL_THRESHOLD = 25000.00m;

        public JobTicketApprovalService(
            IJobTicketRepo jobTicketRepo,
            IProjectRepo projectRepo,
            IEquipmentRepo equipmentRepo,
            IApprovalHistoryRepo approvalHistoryRepo,
            ILogger<JobTicketApprovalService> logger)
        {
            _jobTicketRepo = jobTicketRepo;
            _projectRepo = projectRepo;
            _equipmentRepo = equipmentRepo;
            _approvalHistoryRepo = approvalHistoryRepo;
            _logger = logger;
        }

        /// <summary>
        /// Job ticket approval states (state machine pattern)
        /// </summary>
        public enum JobTicketApprovalStatus
        {
            Draft = 0,
            PendingReview = 1,
            PendingManagerApproval = 2,
            PendingExecutiveApproval = 3,
            Approved = 4,
            Active = 5,
            Completed = 6,
            Invoiced = 7,
            Rejected = 8,
            Cancelled = 9
        }

        /// <summary>
        /// Valid state transitions (state machine definition)
        /// </summary>
        private static readonly Dictionary<JobTicketApprovalStatus, List<JobTicketApprovalStatus>> ValidStateTransitions = new()
        {
            {
                JobTicketApprovalStatus.Draft,
                new List<JobTicketApprovalStatus>
                {
                    JobTicketApprovalStatus.PendingReview,
                    JobTicketApprovalStatus.Cancelled
                }
            },
            {
                JobTicketApprovalStatus.PendingReview,
                new List<JobTicketApprovalStatus>
                {
                    JobTicketApprovalStatus.PendingManagerApproval,
                    JobTicketApprovalStatus.PendingExecutiveApproval,
                    JobTicketApprovalStatus.Approved, // Auto-approve for < $5K
                    JobTicketApprovalStatus.Rejected,
                    JobTicketApprovalStatus.Draft // Send back for revisions
                }
            },
            {
                JobTicketApprovalStatus.PendingManagerApproval,
                new List<JobTicketApprovalStatus>
                {
                    JobTicketApprovalStatus.Approved,
                    JobTicketApprovalStatus.Rejected,
                    JobTicketApprovalStatus.PendingExecutiveApproval // Escalate if needed
                }
            },
            {
                JobTicketApprovalStatus.PendingExecutiveApproval,
                new List<JobTicketApprovalStatus>
                {
                    JobTicketApprovalStatus.Approved,
                    JobTicketApprovalStatus.Rejected
                }
            },
            {
                JobTicketApprovalStatus.Approved,
                new List<JobTicketApprovalStatus>
                {
                    JobTicketApprovalStatus.Active,
                    JobTicketApprovalStatus.Cancelled
                }
            },
            {
                JobTicketApprovalStatus.Active,
                new List<JobTicketApprovalStatus>
                {
                    JobTicketApprovalStatus.Completed,
                    JobTicketApprovalStatus.Cancelled
                }
            },
            {
                JobTicketApprovalStatus.Completed,
                new List<JobTicketApprovalStatus>
                {
                    JobTicketApprovalStatus.Invoiced
                }
            },
            {
                JobTicketApprovalStatus.Invoiced,
                new List<JobTicketApprovalStatus>() // Terminal state
            },
            {
                JobTicketApprovalStatus.Rejected,
                new List<JobTicketApprovalStatus>
                {
                    JobTicketApprovalStatus.Draft // Allow resubmission after revisions
                }
            },
            {
                JobTicketApprovalStatus.Cancelled,
                new List<JobTicketApprovalStatus>() // Terminal state
            }
        };

        /// <summary>
        /// Submit job ticket for approval with automatic routing based on budget
        /// </summary>
        public async Task<ApprovalResult> SubmitForApprovalAsync(
            Guid jobTicketId,
            Guid submittedByUserId,
            string submissionNotes = null)
        {
            var jobTicket = await _jobTicketRepo.GetByIdAsync(jobTicketId);
            if (jobTicket == null)
            {
                return ApprovalResult.Failure("Job ticket not found");
            }

            // Validate current state allows submission
            var currentStatus = (JobTicketApprovalStatus)Enum.Parse(typeof(JobTicketApprovalStatus), jobTicket.Status);
            if (currentStatus != JobTicketApprovalStatus.Draft)
            {
                return ApprovalResult.Failure($"Job ticket cannot be submitted from {currentStatus} status");
            }

            // Validate business rules
            var validation = await ValidateJobTicketForApprovalAsync(jobTicket);
            if (!validation.IsValid)
            {
                return ApprovalResult.Failure(validation.ErrorMessage);
            }

            // Calculate total amount
            decimal totalAmount = CalculateJobTicketTotal(jobTicket);

            // Determine next status based on budget thresholds
            JobTicketApprovalStatus nextStatus;
            string approvalNotes;

            if (totalAmount < AUTO_APPROVE_THRESHOLD)
            {
                // Auto-approve for amounts < $5,000
                nextStatus = JobTicketApprovalStatus.Approved;
                approvalNotes = $"Auto-approved (amount ${totalAmount:N2} < ${AUTO_APPROVE_THRESHOLD:N2})";
                _logger.LogInformation(
                    "Job ticket {JobTicketId} auto-approved. Amount: ${Amount}",
                    jobTicketId,
                    totalAmount);
            }
            else if (totalAmount < MANAGER_APPROVAL_THRESHOLD)
            {
                // Manager approval required for $5K - $25K
                nextStatus = JobTicketApprovalStatus.PendingManagerApproval;
                approvalNotes = $"Manager approval required (amount ${totalAmount:N2})";
                _logger.LogInformation(
                    "Job ticket {JobTicketId} routed to manager approval. Amount: ${Amount}",
                    jobTicketId,
                    totalAmount);
            }
            else
            {
                // Executive approval required for >= $25K
                nextStatus = JobTicketApprovalStatus.PendingExecutiveApproval;
                approvalNotes = $"Executive approval required (amount ${totalAmount:N2} >= ${MANAGER_APPROVAL_THRESHOLD:N2})";
                _logger.LogInformation(
                    "Job ticket {JobTicketId} routed to executive approval. Amount: ${Amount}",
                    jobTicketId,
                    totalAmount);
            }

            // Update job ticket status
            jobTicket.Status = nextStatus.ToString();
            jobTicket.TotalAmount = totalAmount;
            jobTicket.UpdatedAt = DateTime.UtcNow;
            jobTicket.UpdatedBy = submittedByUserId;

            await _jobTicketRepo.UpdateAsync(jobTicket);

            // Create audit trail entry
            await CreateAuditTrailAsync(
                jobTicket,
                currentStatus,
                nextStatus,
                submittedByUserId,
                approvalNotes);

            return ApprovalResult.Success(nextStatus, approvalNotes);
        }

        /// <summary>
        /// Manager approves job ticket
        /// </summary>
        public async Task<ApprovalResult> ApproveByManagerAsync(
            Guid jobTicketId,
            Guid managerId,
            string approvalNotes = null)
        {
            var jobTicket = await _jobTicketRepo.GetByIdAsync(jobTicketId);
            if (jobTicket == null)
            {
                return ApprovalResult.Failure("Job ticket not found");
            }

            var currentStatus = (JobTicketApprovalStatus)Enum.Parse(typeof(JobTicketApprovalStatus), jobTicket.Status);

            // Validate state transition
            if (currentStatus != JobTicketApprovalStatus.PendingManagerApproval)
            {
                return ApprovalResult.Failure($"Job ticket is not pending manager approval (current: {currentStatus})");
            }

            // Validate manager has authority
            var hasAuthority = await ValidateManagerAuthorityAsync(managerId, jobTicket);
            if (!hasAuthority)
            {
                return ApprovalResult.Failure("Manager does not have authority to approve this job ticket");
            }

            // Approve
            var nextStatus = JobTicketApprovalStatus.Approved;
            jobTicket.Status = nextStatus.ToString();
            jobTicket.ApprovedBy = managerId;
            jobTicket.ApprovedAt = DateTime.UtcNow;
            jobTicket.UpdatedAt = DateTime.UtcNow;
            jobTicket.UpdatedBy = managerId;

            await _jobTicketRepo.UpdateAsync(jobTicket);

            // Create audit trail
            await CreateAuditTrailAsync(
                jobTicket,
                currentStatus,
                nextStatus,
                managerId,
                approvalNotes ?? "Approved by manager");

            _logger.LogInformation(
                "Job ticket {JobTicketId} approved by manager {ManagerId}",
                jobTicketId,
                managerId);

            return ApprovalResult.Success(nextStatus, "Job ticket approved by manager");
        }

        /// <summary>
        /// Executive approves job ticket
        /// </summary>
        public async Task<ApprovalResult> ApproveByExecutiveAsync(
            Guid jobTicketId,
            Guid executiveId,
            string approvalNotes = null)
        {
            var jobTicket = await _jobTicketRepo.GetByIdAsync(jobTicketId);
            if (jobTicket == null)
            {
                return ApprovalResult.Failure("Job ticket not found");
            }

            var currentStatus = (JobTicketApprovalStatus)Enum.Parse(typeof(JobTicketApprovalStatus), jobTicket.Status);

            // Validate state transition
            if (currentStatus != JobTicketApprovalStatus.PendingExecutiveApproval)
            {
                return ApprovalResult.Failure($"Job ticket is not pending executive approval (current: {currentStatus})");
            }

            // Validate executive has authority
            var hasAuthority = await ValidateExecutiveAuthorityAsync(executiveId, jobTicket);
            if (!hasAuthority)
            {
                return ApprovalResult.Failure("User does not have executive approval authority");
            }

            // Approve
            var nextStatus = JobTicketApprovalStatus.Approved;
            jobTicket.Status = nextStatus.ToString();
            jobTicket.ApprovedBy = executiveId;
            jobTicket.ApprovedAt = DateTime.UtcNow;
            jobTicket.UpdatedAt = DateTime.UtcNow;
            jobTicket.UpdatedBy = executiveId;

            await _jobTicketRepo.UpdateAsync(jobTicket);

            // Create audit trail
            await CreateAuditTrailAsync(
                jobTicket,
                currentStatus,
                nextStatus,
                executiveId,
                approvalNotes ?? "Approved by executive");

            _logger.LogInformation(
                "Job ticket {JobTicketId} approved by executive {ExecutiveId}",
                jobTicketId,
                executiveId);

            return ApprovalResult.Success(nextStatus, "Job ticket approved by executive");
        }

        /// <summary>
        /// Reject job ticket
        /// </summary>
        public async Task<ApprovalResult> RejectAsync(
            Guid jobTicketId,
            Guid rejectedByUserId,
            string rejectionReason)
        {
            if (string.IsNullOrWhiteSpace(rejectionReason))
            {
                return ApprovalResult.Failure("Rejection reason is required");
            }

            var jobTicket = await _jobTicketRepo.GetByIdAsync(jobTicketId);
            if (jobTicket == null)
            {
                return ApprovalResult.Failure("Job ticket not found");
            }

            var currentStatus = (JobTicketApprovalStatus)Enum.Parse(typeof(JobTicketApprovalStatus), jobTicket.Status);

            // Can only reject from pending approval states
            if (currentStatus != JobTicketApprovalStatus.PendingReview &&
                currentStatus != JobTicketApprovalStatus.PendingManagerApproval &&
                currentStatus != JobTicketApprovalStatus.PendingExecutiveApproval)
            {
                return ApprovalResult.Failure($"Job ticket cannot be rejected from {currentStatus} status");
            }

            // Reject
            var nextStatus = JobTicketApprovalStatus.Rejected;
            jobTicket.Status = nextStatus.ToString();
            jobTicket.RejectedBy = rejectedByUserId;
            jobTicket.RejectedAt = DateTime.UtcNow;
            jobTicket.RejectionReason = rejectionReason;
            jobTicket.UpdatedAt = DateTime.UtcNow;
            jobTicket.UpdatedBy = rejectedByUserId;

            await _jobTicketRepo.UpdateAsync(jobTicket);

            // Create audit trail
            await CreateAuditTrailAsync(
                jobTicket,
                currentStatus,
                nextStatus,
                rejectedByUserId,
                $"Rejected: {rejectionReason}");

            _logger.LogWarning(
                "Job ticket {JobTicketId} rejected by {UserId}. Reason: {Reason}",
                jobTicketId,
                rejectedByUserId,
                rejectionReason);

            return ApprovalResult.Success(nextStatus, $"Job ticket rejected: {rejectionReason}");
        }

        /// <summary>
        /// Start work on approved job ticket
        /// </summary>
        public async Task<ApprovalResult> StartWorkAsync(
            Guid jobTicketId,
            Guid startedByUserId)
        {
            var jobTicket = await _jobTicketRepo.GetByIdAsync(jobTicketId);
            if (jobTicket == null)
            {
                return ApprovalResult.Failure("Job ticket not found");
            }

            var currentStatus = (JobTicketApprovalStatus)Enum.Parse(typeof(JobTicketApprovalStatus), jobTicket.Status);

            if (currentStatus != JobTicketApprovalStatus.Approved)
            {
                return ApprovalResult.Failure($"Job ticket must be approved before starting work (current: {currentStatus})");
            }

            // Check equipment availability
            var equipmentAvailable = await ValidateEquipmentAvailabilityAsync(jobTicket);
            if (!equipmentAvailable.IsValid)
            {
                return ApprovalResult.Failure(equipmentAvailable.ErrorMessage);
            }

            // Start work
            var nextStatus = JobTicketApprovalStatus.Active;
            jobTicket.Status = nextStatus.ToString();
            jobTicket.StartedAt = DateTime.UtcNow;
            jobTicket.StartedBy = startedByUserId;
            jobTicket.UpdatedAt = DateTime.UtcNow;
            jobTicket.UpdatedBy = startedByUserId;

            await _jobTicketRepo.UpdateAsync(jobTicket);

            // Create audit trail
            await CreateAuditTrailAsync(
                jobTicket,
                currentStatus,
                nextStatus,
                startedByUserId,
                "Work started");

            return ApprovalResult.Success(nextStatus, "Work started on job ticket");
        }

        /// <summary>
        /// Complete job ticket work
        /// </summary>
        public async Task<ApprovalResult> CompleteWorkAsync(
            Guid jobTicketId,
            Guid completedByUserId,
            string completionNotes = null)
        {
            var jobTicket = await _jobTicketRepo.GetByIdAsync(jobTicketId);
            if (jobTicket == null)
            {
                return ApprovalResult.Failure("Job ticket not found");
            }

            var currentStatus = (JobTicketApprovalStatus)Enum.Parse(typeof(JobTicketApprovalStatus), jobTicket.Status);

            if (currentStatus != JobTicketApprovalStatus.Active)
            {
                return ApprovalResult.Failure($"Job ticket must be active to complete (current: {currentStatus})");
            }

            // Complete
            var nextStatus = JobTicketApprovalStatus.Completed;
            jobTicket.Status = nextStatus.ToString();
            jobTicket.CompletedAt = DateTime.UtcNow;
            jobTicket.CompletedBy = completedByUserId;
            jobTicket.UpdatedAt = DateTime.UtcNow;
            jobTicket.UpdatedBy = completedByUserId;

            await _jobTicketRepo.UpdateAsync(jobTicket);

            // Create audit trail
            await CreateAuditTrailAsync(
                jobTicket,
                currentStatus,
                nextStatus,
                completedByUserId,
                completionNotes ?? "Work completed");

            return ApprovalResult.Success(nextStatus, "Job ticket work completed");
        }

        /// <summary>
        /// Validate job ticket for approval submission
        /// </summary>
        private async Task<ValidationResult> ValidateJobTicketForApprovalAsync(JobTicket jobTicket)
        {
            // Check if project exists and is active
            var project = await _projectRepo.GetByIdAsync(jobTicket.ProjectId);
            if (project == null)
            {
                return ValidationResult.Failure("Project not found");
            }

            if (!project.IsActive)
            {
                return ValidationResult.Failure("Project is not active");
            }

            // Check if job ticket has line items
            if (jobTicket.LineItems == null || !jobTicket.LineItems.Any())
            {
                return ValidationResult.Failure("Job ticket must have at least one line item");
            }

            // Validate line items
            foreach (var lineItem in jobTicket.LineItems)
            {
                if (lineItem.Quantity <= 0)
                {
                    return ValidationResult.Failure($"Line item {lineItem.Description} has invalid quantity");
                }

                if (lineItem.UnitPrice < 0)
                {
                    return ValidationResult.Failure($"Line item {lineItem.Description} has invalid unit price");
                }
            }

            // Check equipment availability if equipment is assigned
            if (jobTicket.EquipmentAssignments != null && jobTicket.EquipmentAssignments.Any())
            {
                var equipmentCheck = await ValidateEquipmentAvailabilityAsync(jobTicket);
                if (!equipmentCheck.IsValid)
                {
                    return equipmentCheck;
                }
            }

            return ValidationResult.Success();
        }

        /// <summary>
        /// Validate equipment availability
        /// </summary>
        private async Task<ValidationResult> ValidateEquipmentAvailabilityAsync(JobTicket jobTicket)
        {
            foreach (var assignment in jobTicket.EquipmentAssignments ?? Enumerable.Empty<EquipmentAssignment>())
            {
                var equipment = await _equipmentRepo.GetByIdAsync(assignment.EquipmentId);

                if (equipment == null)
                {
                    return ValidationResult.Failure($"Equipment {assignment.EquipmentId} not found");
                }

                if (!equipment.IsAvailable)
                {
                    return ValidationResult.Failure($"Equipment {equipment.Name} is not available");
                }

                if (equipment.Status != "Operational")
                {
                    return ValidationResult.Failure($"Equipment {equipment.Name} is not operational (status: {equipment.Status})");
                }
            }

            return ValidationResult.Success();
        }

        /// <summary>
        /// Calculate total amount for job ticket
        /// </summary>
        private decimal CalculateJobTicketTotal(JobTicket jobTicket)
        {
            decimal total = 0m;

            // Sum all line items
            if (jobTicket.LineItems != null)
            {
                total += jobTicket.LineItems.Sum(li => li.Quantity * li.UnitPrice);
            }

            // Add equipment rental costs if applicable
            if (jobTicket.EquipmentAssignments != null)
            {
                total += jobTicket.EquipmentAssignments.Sum(ea => ea.EstimatedCost);
            }

            return total;
        }

        /// <summary>
        /// Validate manager has authority to approve
        /// </summary>
        private async Task<bool> ValidateManagerAuthorityAsync(Guid managerId, JobTicket jobTicket)
        {
            // Implementation: Check user role, department, approval limits, etc.
            // Placeholder for demonstration
            return true;
        }

        /// <summary>
        /// Validate executive has authority to approve
        /// </summary>
        private async Task<bool> ValidateExecutiveAuthorityAsync(Guid executiveId, JobTicket jobTicket)
        {
            // Implementation: Check user role is Executive/Admin
            // Placeholder for demonstration
            return true;
        }

        /// <summary>
        /// Create audit trail entry for compliance
        /// </summary>
        private async Task CreateAuditTrailAsync(
            JobTicket jobTicket,
            JobTicketApprovalStatus fromStatus,
            JobTicketApprovalStatus toStatus,
            Guid performedByUserId,
            string notes)
        {
            var auditEntry = new ApprovalHistory
            {
                Id = Guid.NewGuid(),
                EntityType = "JobTicket",
                EntityId = jobTicket.Id,
                FromStatus = fromStatus.ToString(),
                ToStatus = toStatus.ToString(),
                PerformedBy = performedByUserId,
                PerformedAt = DateTime.UtcNow,
                Notes = notes,
                TotalAmount = jobTicket.TotalAmount
            };

            await _approvalHistoryRepo.AddAsync(auditEntry);

            _logger.LogInformation(
                "Audit trail created: JobTicket {JobTicketId} transitioned from {FromStatus} to {ToStatus} by {UserId}",
                jobTicket.Id,
                fromStatus,
                toStatus,
                performedByUserId);
        }
    }

    /// <summary>
    /// Approval operation result
    /// </summary>
    public class ApprovalResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string NewStatus { get; set; }

        public static ApprovalResult Success(JobTicketApprovalService.JobTicketApprovalStatus newStatus, string message)
        {
            return new ApprovalResult
            {
                IsSuccess = true,
                NewStatus = newStatus.ToString(),
                Message = message
            };
        }

        public static ApprovalResult Failure(string message)
        {
            return new ApprovalResult
            {
                IsSuccess = false,
                Message = message
            };
        }
    }

    /// <summary>
    /// Validation result
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }

        public static ValidationResult Success()
        {
            return new ValidationResult { IsValid = true };
        }

        public static ValidationResult Failure(string errorMessage)
        {
            return new ValidationResult
            {
                IsValid = false,
                ErrorMessage = errorMessage
            };
        }
    }
}
