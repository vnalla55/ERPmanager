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
    /// Demonstrates equipment rental calculation workflow for construction equipment.
    ///
    /// Business Rules:
    /// - Hourly vs Daily vs Weekly vs Monthly rate selection
    /// - Fuel surcharge calculation
    /// - Operator cost if required
    /// - Maintenance buffer (% of rental cost)
    /// - Delivery/pickup fees
    /// - Insurance cost calculation
    /// - Damage waiver options
    /// - Volume discounts for long-term rentals
    /// - Holiday/weekend premium rates
    /// </summary>
    public class EquipmentRentalCalculationService
    {
        private readonly IEquipmentRepo _equipmentRepo;
        private readonly IProjectRepo _projectRepo;
        private readonly IRentalRateRepo _rentalRateRepo;
        private readonly ILogger<EquipmentRentalCalculationService> _logger;

        // Calculation constants
        private const decimal FUEL_SURCHARGE_PERCENTAGE = 0.15m; // 15% fuel surcharge
        private const decimal MAINTENANCE_BUFFER_PERCENTAGE = 0.05m; // 5% maintenance buffer
        private const decimal INSURANCE_RATE_PER_DAY = 25.00m;
        private const decimal DAMAGE_WAIVER_PERCENTAGE = 0.10m; // 10% of rental cost
        private const decimal WEEKEND_PREMIUM_MULTIPLIER = 1.25m; // 25% premium
        private const decimal HOLIDAY_PREMIUM_MULTIPLIER = 1.50m; // 50% premium

        // Volume discount thresholds
        private static readonly Dictionary<int, decimal> VolumeDiscounts = new()
        {
            { 7, 0.05m },   // 5% discount for 1 week+
            { 14, 0.10m },  // 10% discount for 2 weeks+
            { 30, 0.15m },  // 15% discount for 1 month+
            { 90, 0.20m }   // 20% discount for 3 months+
        };

        public EquipmentRentalCalculationService(
            IEquipmentRepo equipmentRepo,
            IProjectRepo projectRepo,
            IRentalRateRepo rentalRateRepo,
            ILogger<EquipmentRentalCalculationService> logger)
        {
            _equipmentRepo = equipmentRepo;
            _projectRepo = projectRepo;
            _rentalRateRepo = rentalRateRepo;
            _logger = logger;
        }

        /// <summary>
        /// Calculate total rental cost for equipment
        /// </summary>
        public async Task<EquipmentRentalCalculation> CalculateRentalCostAsync(RentalRequest request)
        {
            var calculation = new EquipmentRentalCalculation
            {
                RequestId = request.Id,
                EquipmentId = request.EquipmentId,
                CalculationDate = DateTime.UtcNow
            };

            // Step 1: Get equipment details
            var equipment = await _equipmentRepo.GetByIdAsync(request.EquipmentId);
            if (equipment == null)
            {
                throw new InvalidOperationException($"Equipment {request.EquipmentId} not found");
            }

            calculation.EquipmentName = equipment.Name;
            calculation.EquipmentType = equipment.Type;

            // Step 2: Determine optimal billing period
            var billingPeriod = DetermineOptimalBillingPeriod(request.StartDate, request.EndDate);
            calculation.BillingPeriod = billingPeriod.Period;
            calculation.BillingUnits = billingPeriod.Units;

            // Step 3: Get base rental rate
            var baseRate = await GetRentalRateAsync(equipment, billingPeriod.Period);
            calculation.BaseRate = baseRate;
            calculation.BaseRentalCost = baseRate * billingPeriod.Units;

            // Step 4: Apply volume discount if applicable
            var rentalDays = (request.EndDate - request.StartDate).Days;
            var volumeDiscount = CalculateVolumeDiscount(rentalDays);
            calculation.VolumeDiscountPercentage = volumeDiscount * 100;
            calculation.VolumeDiscountAmount = calculation.BaseRentalCost * volumeDiscount;

            var discountedRentalCost = calculation.BaseRentalCost - calculation.VolumeDiscountAmount;

            // Step 5: Calculate fuel surcharge
            calculation.FuelSurcharge = discountedRentalCost * FUEL_SURCHARGE_PERCENTAGE;

            // Step 6: Calculate maintenance buffer
            calculation.MaintenanceBuffer = discountedRentalCost * MAINTENANCE_BUFFER_PERCENTAGE;

            // Step 7: Calculate operator cost if required
            if (request.RequiresOperator)
            {
                calculation.OperatorCost = await CalculateOperatorCostAsync(request, equipment);
            }

            // Step 8: Calculate delivery/pickup fees
            if (request.RequiresDelivery)
            {
                calculation.DeliveryFee = await CalculateDeliveryFeeAsync(request, equipment);
                calculation.PickupFee = calculation.DeliveryFee; // Usually same as delivery
            }

            // Step 9: Calculate insurance cost
            calculation.InsuranceCost = INSURANCE_RATE_PER_DAY * rentalDays;

            // Step 10: Calculate damage waiver if selected
            if (request.IncludeDamageWaiver)
            {
                calculation.DamageWaiverCost = discountedRentalCost * DAMAGE_WAIVER_PERCENTAGE;
            }

            // Step 11: Apply weekend/holiday premiums
            var premiumCost = CalculatePremiumCharges(request.StartDate, request.EndDate, baseRate);
            calculation.WeekendPremium = premiumCost.WeekendPremium;
            calculation.HolidayPremium = premiumCost.HolidayPremium;

            // Step 12: Calculate subtotal
            calculation.Subtotal =
                discountedRentalCost +
                calculation.FuelSurcharge +
                calculation.MaintenanceBuffer +
                calculation.OperatorCost +
                calculation.DeliveryFee +
                calculation.PickupFee +
                calculation.InsuranceCost +
                calculation.DamageWaiverCost +
                calculation.WeekendPremium +
                calculation.HolidayPremium;

            // Step 13: Calculate tax
            calculation.TaxRate = await GetApplicableTaxRateAsync(request.ProjectId);
            calculation.TaxAmount = calculation.Subtotal * calculation.TaxRate;

            // Step 14: Calculate total
            calculation.TotalCost = calculation.Subtotal + calculation.TaxAmount;

            // Step 15: Calculate daily average
            calculation.DailyAverageCost = calculation.TotalCost / rentalDays;

            _logger.LogInformation(
                "Equipment rental calculation complete. Equipment: {EquipmentName}, " +
                "Duration: {Days} days, Total: ${Total:N2}",
                equipment.Name,
                rentalDays,
                calculation.TotalCost);

            return calculation;
        }

        /// <summary>
        /// Determine optimal billing period (hourly, daily, weekly, monthly)
        /// </summary>
        private BillingPeriodResult DetermineOptimalBillingPeriod(DateTime startDate, DateTime endDate)
        {
            var totalHours = (endDate - startDate).TotalHours;
            var totalDays = (endDate - startDate).Days;

            // Less than 1 day: bill hourly
            if (totalHours < 24)
            {
                return new BillingPeriodResult
                {
                    Period = "Hourly",
                    Units = (decimal)totalHours
                };
            }

            // Less than 7 days: bill daily
            if (totalDays < 7)
            {
                return new BillingPeriodResult
                {
                    Period = "Daily",
                    Units = totalDays
                };
            }

            // Less than 30 days: check if weekly is better
            if (totalDays < 30)
            {
                var weeks = totalDays / 7;
                var remainingDays = totalDays % 7;

                // If remainder is small, bill weekly
                if (remainingDays <= 2)
                {
                    return new BillingPeriodResult
                    {
                        Period = "Weekly",
                        Units = weeks + (remainingDays > 0 ? 1 : 0)
                    };
                }
                else
                {
                    return new BillingPeriodResult
                    {
                        Period = "Daily",
                        Units = totalDays
                    };
                }
            }

            // 30+ days: bill monthly
            var months = totalDays / 30;
            var remainingDaysInMonth = totalDays % 30;

            return new BillingPeriodResult
            {
                Period = "Monthly",
                Units = months + (remainingDaysInMonth > 15 ? 1 : 0) // Round up if > 15 days
            };
        }

        /// <summary>
        /// Get rental rate for equipment and billing period
        /// </summary>
        private async Task<decimal> GetRentalRateAsync(Equipment equipment, string billingPeriod)
        {
            var rate = await _rentalRateRepo.GetRateAsync(equipment.Id, billingPeriod);

            if (rate == null)
            {
                // Fallback to default rates if not configured
                return billingPeriod switch
                {
                    "Hourly" => equipment.HourlyRate ?? 50.00m,
                    "Daily" => equipment.DailyRate ?? 350.00m,
                    "Weekly" => equipment.WeeklyRate ?? 2000.00m,
                    "Monthly" => equipment.MonthlyRate ?? 6500.00m,
                    _ => throw new InvalidOperationException($"Unknown billing period: {billingPeriod}")
                };
            }

            return rate.Rate;
        }

        /// <summary>
        /// Calculate volume discount based on rental duration
        /// </summary>
        private decimal CalculateVolumeDiscount(int rentalDays)
        {
            // Find highest applicable discount
            var applicableDiscount = VolumeDiscounts
                .Where(kvp => rentalDays >= kvp.Key)
                .OrderByDescending(kvp => kvp.Value)
                .FirstOrDefault();

            return applicableDiscount.Value;
        }

        /// <summary>
        /// Calculate operator cost
        /// </summary>
        private async Task<decimal> CalculateOperatorCostAsync(RentalRequest request, Equipment equipment)
        {
            // Operator rates vary by equipment type and skill level required
            decimal hourlyOperatorRate = equipment.Type switch
            {
                "Excavator" => 45.00m,
                "Crane" => 75.00m,
                "Dozer" => 50.00m,
                "Loader" => 40.00m,
                "Grader" => 55.00m,
                _ => 35.00m // Default operator rate
            };

            var rentalHours = (request.EndDate - request.StartDate).TotalHours;

            // Assume 8-hour workday
            var workHours = Math.Min(rentalHours, (request.EndDate - request.StartDate).Days * 8);

            return hourlyOperatorRate * (decimal)workHours;
        }

        /// <summary>
        /// Calculate delivery fee based on distance
        /// </summary>
        private async Task<decimal> CalculateDeliveryFeeAsync(RentalRequest request, Equipment equipment)
        {
            // Get project location
            var project = await _projectRepo.GetByIdAsync(request.ProjectId);

            if (project?.Location == null || string.IsNullOrEmpty(request.DeliveryAddress))
            {
                // Default delivery fee if location not specified
                return 150.00m;
            }

            // Calculate distance (simplified - in real system would use geocoding API)
            var distanceMiles = CalculateDistance(equipment.YardLocation, request.DeliveryAddress);

            // Base delivery fee + per-mile charge
            var baseDeliveryFee = 100.00m;
            var perMileCharge = 3.50m;

            var deliveryFee = baseDeliveryFee + (distanceMiles * perMileCharge);

            // Add heavy equipment surcharge for large equipment
            if (equipment.Weight > 50000) // Over 50,000 lbs
            {
                deliveryFee *= 1.5m; // 50% surcharge for heavy equipment
            }

            return deliveryFee;
        }

        /// <summary>
        /// Calculate weekend and holiday premium charges
        /// </summary>
        private PremiumCharges CalculatePremiumCharges(DateTime startDate, DateTime endDate, decimal baseRate)
        {
            var premiumCharges = new PremiumCharges();

            var currentDate = startDate.Date;
            while (currentDate <= endDate.Date)
            {
                // Weekend premium (Saturday/Sunday)
                if (currentDate.DayOfWeek == DayOfWeek.Saturday ||
                    currentDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    premiumCharges.WeekendPremium += baseRate * (WEEKEND_PREMIUM_MULTIPLIER - 1);
                }

                // Holiday premium (simplified - in real system would check holiday calendar)
                if (IsHoliday(currentDate))
                {
                    premiumCharges.HolidayPremium += baseRate * (HOLIDAY_PREMIUM_MULTIPLIER - 1);
                }

                currentDate = currentDate.AddDays(1);
            }

            return premiumCharges;
        }

        /// <summary>
        /// Get applicable tax rate for project location
        /// </summary>
        private async Task<decimal> GetApplicableTaxRateAsync(Guid projectId)
        {
            var project = await _projectRepo.GetByIdAsync(projectId);

            // Tax rate varies by state/county
            // This is simplified - real system would look up tax jurisdiction
            return project?.State switch
            {
                "CA" => 0.0825m, // California
                "TX" => 0.0625m, // Texas
                "NY" => 0.08875m, // New York
                "FL" => 0.06m, // Florida
                _ => 0.07m // Default 7%
            };
        }

        /// <summary>
        /// Calculate distance between two locations (simplified)
        /// </summary>
        private decimal CalculateDistance(string location1, string location2)
        {
            // Simplified calculation - real system would use geocoding API
            // For demonstration, return random distance between 5-50 miles
            return 25.0m;
        }

        /// <summary>
        /// Check if date is a holiday
        /// </summary>
        private bool IsHoliday(DateTime date)
        {
            // Simplified holiday check - real system would use holiday calendar
            var holidays = new List<DateTime>
            {
                new DateTime(date.Year, 1, 1),   // New Year's Day
                new DateTime(date.Year, 7, 4),   // Independence Day
                new DateTime(date.Year, 12, 25)  // Christmas
            };

            return holidays.Any(h => h.Date == date.Date);
        }
    }

    /// <summary>
    /// Equipment rental request
    /// </summary>
    public class RentalRequest
    {
        public Guid Id { get; set; }
        public Guid EquipmentId { get; set; }
        public Guid ProjectId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool RequiresOperator { get; set; }
        public bool RequiresDelivery { get; set; }
        public string DeliveryAddress { get; set; }
        public bool IncludeDamageWaiver { get; set; }
    }

    /// <summary>
    /// Equipment rental calculation result
    /// </summary>
    public class EquipmentRentalCalculation
    {
        public Guid RequestId { get; set; }
        public Guid EquipmentId { get; set; }
        public string EquipmentName { get; set; }
        public string EquipmentType { get; set; }
        public DateTime CalculationDate { get; set; }

        // Billing details
        public string BillingPeriod { get; set; } // "Hourly", "Daily", "Weekly", "Monthly"
        public decimal BillingUnits { get; set; }
        public decimal BaseRate { get; set; }

        // Cost breakdown
        public decimal BaseRentalCost { get; set; }
        public decimal VolumeDiscountPercentage { get; set; }
        public decimal VolumeDiscountAmount { get; set; }
        public decimal FuelSurcharge { get; set; }
        public decimal MaintenanceBuffer { get; set; }
        public decimal OperatorCost { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal PickupFee { get; set; }
        public decimal InsuranceCost { get; set; }
        public decimal DamageWaiverCost { get; set; }
        public decimal WeekendPremium { get; set; }
        public decimal HolidayPremium { get; set; }

        // Totals
        public decimal Subtotal { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalCost { get; set; }
        public decimal DailyAverageCost { get; set; }

        /// <summary>
        /// Get detailed cost breakdown for display
        /// </summary>
        public List<CostLineItem> GetCostBreakdown()
        {
            var breakdown = new List<CostLineItem>
            {
                new CostLineItem("Base Rental", $"{BillingUnits} {BillingPeriod} @ ${BaseRate:N2}", BaseRentalCost)
            };

            if (VolumeDiscountAmount > 0)
            {
                breakdown.Add(new CostLineItem("Volume Discount", $"{VolumeDiscountPercentage:N1}%", -VolumeDiscountAmount));
            }

            if (FuelSurcharge > 0)
            {
                breakdown.Add(new CostLineItem("Fuel Surcharge", $"{FUEL_SURCHARGE_PERCENTAGE * 100}%", FuelSurcharge));
            }

            if (MaintenanceBuffer > 0)
            {
                breakdown.Add(new CostLineItem("Maintenance Buffer", $"{MAINTENANCE_BUFFER_PERCENTAGE * 100}%", MaintenanceBuffer));
            }

            if (OperatorCost > 0)
            {
                breakdown.Add(new CostLineItem("Operator", "Included", OperatorCost));
            }

            if (DeliveryFee > 0)
            {
                breakdown.Add(new CostLineItem("Delivery", "", DeliveryFee));
            }

            if (PickupFee > 0)
            {
                breakdown.Add(new CostLineItem("Pickup", "", PickupFee));
            }

            if (InsuranceCost > 0)
            {
                breakdown.Add(new CostLineItem("Insurance", "", InsuranceCost));
            }

            if (DamageWaiverCost > 0)
            {
                breakdown.Add(new CostLineItem("Damage Waiver", $"{DAMAGE_WAIVER_PERCENTAGE * 100}%", DamageWaiverCost));
            }

            if (WeekendPremium > 0)
            {
                breakdown.Add(new CostLineItem("Weekend Premium", "", WeekendPremium));
            }

            if (HolidayPremium > 0)
            {
                breakdown.Add(new CostLineItem("Holiday Premium", "", HolidayPremium));
            }

            breakdown.Add(new CostLineItem("Subtotal", "", Subtotal));
            breakdown.Add(new CostLineItem("Tax", $"{TaxRate * 100:N2}%", TaxAmount));
            breakdown.Add(new CostLineItem("Total", "", TotalCost, isTotal: true));

            return breakdown;
        }
    }

    public class CostLineItem
    {
        public string Description { get; set; }
        public string Details { get; set; }
        public decimal Amount { get; set; }
        public bool IsTotal { get; set; }

        public CostLineItem(string description, string details, decimal amount, bool isTotal = false)
        {
            Description = description;
            Details = details;
            Amount = amount;
            IsTotal = isTotal;
        }
    }

    public class BillingPeriodResult
    {
        public string Period { get; set; }
        public decimal Units { get; set; }
    }

    public class PremiumCharges
    {
        public decimal WeekendPremium { get; set; }
        public decimal HolidayPremium { get; set; }
    }
}
