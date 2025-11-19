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
    /// Demonstrates change order validation workflow for construction projects.
    ///
    /// Business Rules:
    /// - Change orders must be approved by customer before execution
    /// - Budget impact must be calculated and validated
    /// - Schedule impact must be assessed
    /// - Material availability must be verified
    /// - Subcontractor approval required if affected
    /// - All change orders must have supporting documentation
    /// - Change orders > 10% of original contract require re-bidding
    /// </summary>
    public class ChangeOrderValidationService
    {
        private readonly IChangeOrderRepo _changeOrderRepo;
        private readonly IProjectRepo _projectRepo;
        private readonly ICustomerRepo _customerRepo;
        private readonly IMaterialRepo _materialRepo;
        private readonly ISubcontractorRepo _subcontractorRepo;
        private readonly ILogger<ChangeOrderValidationService> _logger;

        // Validation thresholds
        private const decimal REBID_THRESHOLD_PERCENTAGE = 0.10m; // 10% of original contract
        private const int MAX_SCHEDULE_DELAY_DAYS = 30;
        private const decimal MAX_BUDGET_INCREASE_PERCENTAGE = 0.25m; // 25%

        public ChangeOrderValidationService(
            IChangeOrderRepo changeOrderRepo,
            IProjectRepo projectRepo,
            ICustomerRepo customerRepo,
            IMaterialRepo materialRepo,
            ISubcontractorRepo subcontractorRepo,
            ILogger<ChangeOrderValidationService> logger)
        {
            _changeOrderRepo = changeOrderRepo;
            _projectRepo = projectRepo;
            _customerRepo = customerRepo;
            _materialRepo = materialRepo;
            _subcontractorRepo = subcontractorRepo;
            _logger = logger;
        }

        /// <summary>
        /// Validate change order before submission
        /// </summary>
        public async Task<ChangeOrderValidationResult> ValidateChangeOrderAsync(ChangeOrder changeOrder)
        {
            var result = new ChangeOrderValidationResult
            {
                ChangeOrderId = changeOrder.Id,
                ValidationTimestamp = DateTime.UtcNow
            };

            // Step 1: Validate project exists and is active
            var projectValidation = await ValidateProjectAsync(changeOrder.ProjectId);
            result.AddValidation("Project Status", projectValidation);

            if (!projectValidation.IsValid)
            {
                result.OverallStatus = "Failed";
                return result;
            }

            // Step 2: Calculate budget impact
            var budgetValidation = await ValidateBudgetImpactAsync(changeOrder);
            result.AddValidation("Budget Impact", budgetValidation);

            // Step 3: Calculate schedule impact
            var scheduleValidation = await ValidateScheduleImpactAsync(changeOrder);
            result.AddValidation("Schedule Impact", scheduleValidation);

            // Step 4: Verify material availability
            var materialValidation = await ValidateMaterialAvailabilityAsync(changeOrder);
            result.AddValidation("Material Availability", materialValidation);

            // Step 5: Check subcontractor impact
            var subcontractorValidation = await ValidateSubcontractorImpactAsync(changeOrder);
            result.AddValidation("Subcontractor Impact", subcontractorValidation);

            // Step 6: Verify documentation is complete
            var documentationValidation = ValidateDocumentation(changeOrder);
            result.AddValidation("Documentation", documentationValidation);

            // Step 7: Check if re-bidding required
            var rebidValidation = await ValidateRebidRequirementAsync(changeOrder);
            result.AddValidation("Re-bid Requirement", rebidValidation);

            // Determine overall status
            var allValidations = new[]
            {
                projectValidation,
                budgetValidation,
                scheduleValidation,
                materialValidation,
                subcontractorValidation,
                documentationValidation,
                rebidValidation
            };

            if (allValidations.All(v => v.IsValid))
            {
                result.OverallStatus = "Approved";
                result.ApprovalRequired = DetermineApprovalLevel(changeOrder, budgetValidation);
            }
            else if (allValidations.Any(v => v.Severity == "Critical"))
            {
                result.OverallStatus = "Rejected";
            }
            else
            {
                result.OverallStatus = "RequiresRevision";
            }

            _logger.LogInformation(
                "Change order {ChangeOrderId} validated. Status: {Status}, Validations: {Count}",
                changeOrder.Id,
                result.OverallStatus,
                result.Validations.Count);

            return result;
        }

        /// <summary>
        /// Validate project is active and can accept change orders
        /// </summary>
        private async Task<ValidationCheck> ValidateProjectAsync(Guid projectId)
        {
            var project = await _projectRepo.GetByIdAsync(projectId);

            if (project == null)
            {
                return new ValidationCheck
                {
                    IsValid = false,
                    Severity = "Critical",
                    Message = "Project not found",
                    Details = $"Project ID {projectId} does not exist in the system"
                };
            }

            if (!project.IsActive)
            {
                return new ValidationCheck
                {
                    IsValid = false,
                    Severity = "Critical",
                    Message = "Project is not active",
                    Details = $"Project status: {project.Status}"
                };
            }

            if (project.Status == "Completed" || project.Status == "Closed")
            {
                return new ValidationCheck
                {
                    IsValid = false,
                    Severity = "Critical",
                    Message = "Cannot add change orders to completed project",
                    Details = $"Project completed on {project.CompletedDate:yyyy-MM-dd}"
                };
            }

            return new ValidationCheck
            {
                IsValid = true,
                Message = "Project is active and can accept change orders",
                Details = $"Project: {project.Name}, Status: {project.Status}"
            };
        }

        /// <summary>
        /// Validate budget impact of change order
        /// </summary>
        private async Task<ValidationCheck> ValidateBudgetImpactAsync(ChangeOrder changeOrder)
        {
            var project = await _projectRepo.GetByIdAsync(changeOrder.ProjectId);
            var originalContractValue = project.ContractValue;
            var currentProjectCost = project.TotalCost;
            var changeOrderCost = changeOrder.EstimatedCost;

            // Calculate percentage increase
            var percentageIncrease = (changeOrderCost / originalContractValue) * 100;

            // Calculate new total cost
            var newTotalCost = currentProjectCost + changeOrderCost;
            var totalPercentageIncrease = ((newTotalCost - originalContractValue) / originalContractValue) * 100;

            if (totalPercentageIncrease > (MAX_BUDGET_INCREASE_PERCENTAGE * 100))
            {
                return new ValidationCheck
                {
                    IsValid = false,
                    Severity = "Critical",
                    Message = $"Total budget increase exceeds {MAX_BUDGET_INCREASE_PERCENTAGE * 100}% limit",
                    Details = $"Original: ${originalContractValue:N2}, " +
                             $"New Total: ${newTotalCost:N2}, " +
                             $"Increase: {totalPercentageIncrease:N2}%"
                };
            }

            if (percentageIncrease > (REBID_THRESHOLD_PERCENTAGE * 100))
            {
                return new ValidationCheck
                {
                    IsValid = true,
                    Severity = "Warning",
                    Message = $"Change order exceeds {REBID_THRESHOLD_PERCENTAGE * 100}% of original contract - re-bidding recommended",
                    Details = $"Change order: ${changeOrderCost:N2}, " +
                             $"Original contract: ${originalContractValue:N2}, " +
                             $"Percentage: {percentageIncrease:N2}%"
                };
            }

            return new ValidationCheck
            {
                IsValid = true,
                Message = "Budget impact is within acceptable limits",
                Details = $"Change order cost: ${changeOrderCost:N2}, " +
                         $"Percentage of original: {percentageIncrease:N2}%"
            };
        }

        /// <summary>
        /// Validate schedule impact of change order
        /// </summary>
        private async Task<ValidationCheck> ValidateScheduleImpactAsync(ChangeOrder changeOrder)
        {
            var project = await _projectRepo.GetByIdAsync(changeOrder.ProjectId);

            if (changeOrder.EstimatedDuration <= 0)
            {
                return new ValidationCheck
                {
                    IsValid = false,
                    Severity = "Warning",
                    Message = "Change order duration not specified",
                    Details = "Please provide estimated duration for schedule impact analysis"
                };
            }

            var currentCompletionDate = project.EstimatedCompletionDate;
            var newCompletionDate = currentCompletionDate.AddDays(changeOrder.EstimatedDuration);
            var scheduleDelay = (newCompletionDate - currentCompletionDate).Days;

            if (scheduleDelay > MAX_SCHEDULE_DELAY_DAYS)
            {
                return new ValidationCheck
                {
                    IsValid = false,
                    Severity = "Critical",
                    Message = $"Schedule delay exceeds {MAX_SCHEDULE_DELAY_DAYS} day limit",
                    Details = $"Current completion: {currentCompletionDate:yyyy-MM-dd}, " +
                             $"New completion: {newCompletionDate:yyyy-MM-dd}, " +
                             $"Delay: {scheduleDelay} days"
                };
            }

            if (scheduleDelay > 14)
            {
                return new ValidationCheck
                {
                    IsValid = true,
                    Severity = "Warning",
                    Message = "Significant schedule delay - customer notification required",
                    Details = $"Schedule delay: {scheduleDelay} days, " +
                             $"New completion date: {newCompletionDate:yyyy-MM-dd}"
                };
            }

            return new ValidationCheck
            {
                IsValid = true,
                Message = "Schedule impact is acceptable",
                Details = $"Additional duration: {changeOrder.EstimatedDuration} days, " +
                         $"New completion: {newCompletionDate:yyyy-MM-dd}"
            };
        }

        /// <summary>
        /// Validate material availability for change order
        /// </summary>
        private async Task<ValidationCheck> ValidateMaterialAvailabilityAsync(ChangeOrder changeOrder)
        {
            if (changeOrder.Materials == null || !changeOrder.Materials.Any())
            {
                return new ValidationCheck
                {
                    IsValid = true,
                    Message = "No materials required for this change order"
                };
            }

            var unavailableMaterials = new List<string>();
            var longLeadTimeMaterials = new List<string>();

            foreach (var material in changeOrder.Materials)
            {
                var materialInfo = await _materialRepo.GetByIdAsync(material.MaterialId);

                if (materialInfo == null)
                {
                    unavailableMaterials.Add($"{material.Description} (not found)");
                    continue;
                }

                if (materialInfo.QuantityOnHand < material.QuantityRequired)
                {
                    var shortfall = material.QuantityRequired - materialInfo.QuantityOnHand;
                    unavailableMaterials.Add($"{materialInfo.Name} (short by {shortfall} {materialInfo.Unit})");
                }

                if (materialInfo.LeadTimeDays > 30)
                {
                    longLeadTimeMaterials.Add($"{materialInfo.Name} ({materialInfo.LeadTimeDays} days)");
                }
            }

            if (unavailableMaterials.Any())
            {
                return new ValidationCheck
                {
                    IsValid = false,
                    Severity = "Critical",
                    Message = "Required materials are not available",
                    Details = $"Unavailable: {string.Join(", ", unavailableMaterials)}"
                };
            }

            if (longLeadTimeMaterials.Any())
            {
                return new ValidationCheck
                {
                    IsValid = true,
                    Severity = "Warning",
                    Message = "Some materials have long lead times",
                    Details = $"Long lead time items: {string.Join(", ", longLeadTimeMaterials)}"
                };
            }

            return new ValidationCheck
            {
                IsValid = true,
                Message = "All materials are available",
                Details = $"{changeOrder.Materials.Count} materials verified"
            };
        }

        /// <summary>
        /// Validate subcontractor impact
        /// </summary>
        private async Task<ValidationCheck> ValidateSubcontractorImpactAsync(ChangeOrder changeOrder)
        {
            if (changeOrder.AffectedSubcontractors == null || !changeOrder.AffectedSubcontractors.Any())
            {
                return new ValidationCheck
                {
                    IsValid = true,
                    Message = "No subcontractor impact"
                };
            }

            var pendingApprovals = new List<string>();

            foreach (var subcontractorId in changeOrder.AffectedSubcontractors)
            {
                var subcontractor = await _subcontractorRepo.GetByIdAsync(subcontractorId);

                if (subcontractor == null)
                {
                    pendingApprovals.Add($"Subcontractor {subcontractorId} not found");
                    continue;
                }

                // Check if subcontractor has approved the change
                var hasApproved = changeOrder.SubcontractorApprovals?.Any(a =>
                    a.SubcontractorId == subcontractorId && a.IsApproved) ?? false;

                if (!hasApproved)
                {
                    pendingApprovals.Add(subcontractor.CompanyName);
                }
            }

            if (pendingApprovals.Any())
            {
                return new ValidationCheck
                {
                    IsValid = false,
                    Severity = "Warning",
                    Message = "Subcontractor approval required",
                    Details = $"Pending approval from: {string.Join(", ", pendingApprovals)}"
                };
            }

            return new ValidationCheck
            {
                IsValid = true,
                Message = "All affected subcontractors have approved",
                Details = $"{changeOrder.AffectedSubcontractors.Count} subcontractors approved"
            };
        }

        /// <summary>
        /// Validate documentation completeness
        /// </summary>
        private ValidationCheck ValidateDocumentation(ChangeOrder changeOrder)
        {
            var missingDocuments = new List<string>();

            // Required documents
            if (string.IsNullOrWhiteSpace(changeOrder.Description))
            {
                missingDocuments.Add("Description");
            }

            if (string.IsNullOrWhiteSpace(changeOrder.Justification))
            {
                missingDocuments.Add("Justification");
            }

            if (changeOrder.Attachments == null || !changeOrder.Attachments.Any())
            {
                missingDocuments.Add("Supporting documents/drawings");
            }

            if (changeOrder.EstimatedCost <= 0)
            {
                missingDocuments.Add("Cost estimate");
            }

            if (missingDocuments.Any())
            {
                return new ValidationCheck
                {
                    IsValid = false,
                    Severity = "Warning",
                    Message = "Incomplete documentation",
                    Details = $"Missing: {string.Join(", ", missingDocuments)}"
                };
            }

            return new ValidationCheck
            {
                IsValid = true,
                Message = "All required documentation is complete",
                Details = $"{changeOrder.Attachments?.Count ?? 0} documents attached"
            };
        }

        /// <summary>
        /// Validate if re-bidding is required
        /// </summary>
        private async Task<ValidationCheck> ValidateRebidRequirementAsync(ChangeOrder changeOrder)
        {
            var project = await _projectRepo.GetByIdAsync(changeOrder.ProjectId);
            var originalContractValue = project.ContractValue;
            var changeOrderCost = changeOrder.EstimatedCost;
            var percentageIncrease = (changeOrderCost / originalContractValue);

            if (percentageIncrease > REBID_THRESHOLD_PERCENTAGE)
            {
                return new ValidationCheck
                {
                    IsValid = true,
                    Severity = "Warning",
                    Message = $"Re-bidding required (change order > {REBID_THRESHOLD_PERCENTAGE * 100}% of contract)",
                    Details = $"Change order: ${changeOrderCost:N2}, " +
                             $"Original contract: ${originalContractValue:N2}, " +
                             $"Percentage: {percentageIncrease * 100:N2}%. " +
                             "Competitive bids should be obtained."
                };
            }

            return new ValidationCheck
            {
                IsValid = true,
                Message = "Re-bidding not required",
                Details = $"Change order is {percentageIncrease * 100:N2}% of original contract"
            };
        }

        /// <summary>
        /// Determine approval level required based on validation results
        /// </summary>
        private string DetermineApprovalLevel(ChangeOrder changeOrder, ValidationCheck budgetValidation)
        {
            var changeOrderCost = changeOrder.EstimatedCost;

            if (changeOrderCost < 5000)
            {
                return "Project Manager";
            }
            else if (changeOrderCost < 25000)
            {
                return "Operations Manager + Customer";
            }
            else if (changeOrderCost < 100000)
            {
                return "Executive + Customer";
            }
            else
            {
                return "Board + Customer + Re-bid";
            }
        }
    }

    /// <summary>
    /// Change order validation result
    /// </summary>
    public class ChangeOrderValidationResult
    {
        public Guid ChangeOrderId { get; set; }
        public DateTime ValidationTimestamp { get; set; }
        public string OverallStatus { get; set; } // "Approved", "RequiresRevision", "Rejected"
        public string ApprovalRequired { get; set; }
        public List<ValidationItem> Validations { get; set; } = new List<ValidationItem>();

        public void AddValidation(string category, ValidationCheck check)
        {
            Validations.Add(new ValidationItem
            {
                Category = category,
                IsValid = check.IsValid,
                Severity = check.Severity,
                Message = check.Message,
                Details = check.Details
            });
        }
    }

    public class ValidationItem
    {
        public string Category { get; set; }
        public bool IsValid { get; set; }
        public string Severity { get; set; } // "Critical", "Warning", "Info"
        public string Message { get; set; }
        public string Details { get; set; }
    }

    public class ValidationCheck
    {
        public bool IsValid { get; set; }
        public string Severity { get; set; } = "Info";
        public string Message { get; set; }
        public string Details { get; set; }
    }
}
