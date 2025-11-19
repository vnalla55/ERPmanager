---
name: construction-workflows
version: 1.0.0
category: domain/construction
tags: [construction, business-logic, workflows, compliance, job-tickets]
description: Construction industry domain knowledge and business workflows for SoloManager. Use when validating business logic for construction workflows, understanding equipment rental processes, implementing change order approvals, or designing financial operations.
author: Stephen Baltazar
last_updated: 2025-11-18
applies_to: SoloManager Construction Management System
related_agents: [construction-domain-expert]
related_skills: []
---
# Construction Management Workflows for SoloManager

## Overview
Comprehensive construction industry domain knowledge, business workflows, and compliance requirements specific to the SoloManager construction management system.

## When to Use This Skill
- Validating business logic for construction workflows
- Understanding equipment rental and job ticket processes
- Implementing change order approval workflows
- Designing financial operations (AP, AR, billing)
- Ensuring compliance with construction industry standards

## Construction Industry Fundamentals

### Core Business Entities

#### 1. Projects
**Lifecycle:** Estimation â†’ Approval â†’ Execution â†’ Completion â†’ Billing

**Key Attributes:**
- AFE Number (Authorization for Expenditure)
- Project Manager
- Customer/Owner
- Budget vs Actual tracking
- Change Order Management

**Business Rules:**
- Projects can have multiple job tickets
- Projects can have multiple change orders
- Budget cannot be exceeded without approved change orders
- Projects must have valid AFE number before work begins

#### 2. Job Tickets
**Purpose:** Work order tracking and billing units

**Lifecycle:** Created â†’ Assigned â†’ In Progress â†’ Completed â†’ Invoiced â†’ Paid

**Key Attributes:**
- Job Ticket Number (unique identifier)
- Associated Project
- Equipment/Resources assigned
- Labor hours
- Materials used
- Status (Active, Completed, Invoiced, Cancelled)

**Business Rules:**
- Job tickets must be linked to a project
- Cannot invoice until status = Completed
- Cannot delete if invoiced
- Must have category assignment (excavation, grading, hauling, etc.)

#### 3. Equipment & Fleet
**Purpose:** Asset tracking, rental management, utilization monitoring

**Types:**
- Heavy Equipment (excavators, dozers, loaders)
- Trucks (dump trucks, water trucks, service trucks)
- Small Equipment (compressors, generators, pumps)
- Specialty Equipment (GPS systems, pile drivers)

**Business Rules:**
- Equipment must have maintenance schedule
- Rental rates vary by customer (price sheets)
- Equipment cannot be double-booked
- Out-of-service equipment cannot be assigned to tickets

#### 4. Change Orders
**Purpose:** Scope modifications and budget adjustments

**Workflow:** Request â†’ Review â†’ Approval â†’ Execution â†’ Billing

**Key Attributes:**
- Original project scope
- Proposed changes
- Cost impact
- Approval chain
- Customer signature required

**Business Rules:**
- Change orders require customer approval before work
- Budget adjustments update project totals
- Multiple approval levels based on amount
- Cannot invoice change order work until approved

### Industry-Specific Workflows

## Workflow 1: Equipment Rental Process

**Steps:**
1. **Availability Check**
   - Query available equipment by type and date range
   - Check maintenance schedule
   - Verify equipment status (Active, Out-of-Service)

2. **Rate Determination**
   - Customer-specific price sheet
   - Equipment type base rate
   - Quantity discounts
   - Peak/off-peak pricing

3. **Reservation/Assignment**
   - Link equipment to job ticket
   - Update equipment status
   - Schedule delivery/pickup
   - Assign operator (if applicable)

4. **Usage Tracking**
   - Daily/hourly usage logs
   - Fuel consumption
   - Operator time
   - Location tracking (GPS)

5. **Return and Billing**
   - Verify hours/days used
   - Damage assessment
   - Generate line items for invoice
   - Update equipment availability

**Business Rules:**
```csharp
// Equipment rental validation
public bool CanRentEquipment(Equipment equipment, DateTime startDate, DateTime endDate)
{
    // Rule 1: Equipment must be active
    if (equipment.Status != "Active")
        return false;

    // Rule 2: No maintenance scheduled during rental period
    if (HasMaintenanceScheduled(equipment.Id, startDate, endDate))
        return false;

    // Rule 3: Equipment not already assigned
    if (IsEquipmentAssigned(equipment.Id, startDate, endDate))
        return false;

    return true;
}
```

## Workflow 2: Job Ticket Lifecycle

**Phase 1: Creation**
- Customer request received
- Project assignment
- Scope definition
- Resource estimation
- Category assignment (excavation, grading, hauling)

**Phase 2: Planning**
- Equipment allocation
- Crew assignment
- Material ordering
- Schedule coordination

**Phase 3: Execution**
- Work begins (status: In Progress)
- Daily time tracking
- Material usage logged
- Equipment hours tracked
- Field photos/documentation

**Phase 4: Completion**
- Work verification
- Customer sign-off
- Status changed to Completed
- Final costs calculated

**Phase 5: Invoicing**
- Generate invoice from job ticket
- Include labor, equipment, materials
- Apply markup/profit margin
- Customer pricing applied
- Status changed to Invoiced

**Business Logic:**
```csharp
// Job ticket status transition rules
public bool CanChangeStatus(JobTicket ticket, string newStatus)
{
    // Can only invoice completed tickets
    if (newStatus == "Invoiced" && ticket.Status != "Completed")
        return false;

    // Cannot reopen invoiced tickets
    if (ticket.Status == "Invoiced" && newStatus != "Paid")
        return false;

    // Cannot delete tickets with hours/materials
    if (newStatus == "Cancelled" && (ticket.TotalHours > 0 || ticket.MaterialCost > 0))
        return false;

    return true;
}
```

## Workflow 3: Change Order Process

**Initiation:**
- Field condition discovery (unexpected rock, utilities, etc.)
- Customer request for scope addition
- Engineering directive
- Regulatory requirement

**Approval Workflow:**
```
Level 1: Project Manager Review â†’ Estimating
Level 2: Operations Manager â†’ Cost Verification
Level 3: Customer Approval â†’ Signature Required
Level 4: Accounting Review â†’ Budget Update
```

**Thresholds:**
- <$5,000: Project Manager approval
- $5,000-$25,000: Operations Manager + Customer
- $25,000-$100,000: VP + Customer signature
- >$100,000: Executive approval + Customer signature

**Business Rules:**
```csharp
// Change order approval requirements
public List<string> GetRequiredApprovers(ChangeOrder co)
{
    var approvers = new List<string>();

    if (co.Amount >= 5000)
        approvers.Add("Operations Manager");

    if (co.Amount >= 25000)
        approvers.Add("VP of Operations");

    if (co.Amount >= 100000)
        approvers.Add("Executive Team");

    // Customer always approves
    approvers.Add("Customer");

    return approvers;
}
```

## Workflow 4: Purchase Order Management

**Creation:**
- Vendor selection
- Material/service specification
- Pricing negotiation
- PO generation

**Approval Workflow:**
```
<$1,000: Auto-approved (system)
$1,000-$10,000: Project Manager
$10,000-$50,000: Operations Manager
>$50,000: VP + CFO
```

**Receipt:**
- Goods received
- Quality inspection
- Quantity verification
- PO status updated to Received

**Invoice Matching (3-Way Match):**
1. Purchase Order amount
2. Goods Receipt quantity
3. Vendor Invoice amount

**Rules:**
- Cannot pay invoice without PO
- Invoice amount cannot exceed PO by >10%
- Partial receipts allowed
- Vendor cannot invoice unreceived items

## Workflow 5: Financial Operations

### Accounts Receivable (AR)
**Invoice Generation:**
```
Job Ticket Completed â†’
  Calculate Labor (hours Ã— rate) â†’
  Calculate Equipment (hours Ã— rental rate) â†’
  Calculate Materials (quantity Ã— cost + markup) â†’
  Apply Customer Pricing â†’
  Generate Invoice â†’
  Send to Customer â†’
  Track Aging
```

**Payment Terms:**
- Net 30: Standard (30 days)
- Net 15: Preferred customers
- Net 60: Government/large contractors
- Progress Billing: Monthly based on % complete

**Aging Buckets:**
- Current (0-30 days)
- 30-60 days
- 60-90 days
- 90+ days (collections required)

### Accounts Payable (AP)
**Payment Workflow:**
```
Vendor Invoice Received â†’
  Match to PO â†’
  Verify Goods Receipt â†’
  Approve for Payment â†’
  Schedule Payment (based on terms) â†’
  Generate Check/ACH â†’
  Record Payment
```

**Payment Terms:**
- Early payment discount: 2/10 Net 30 (2% discount if paid in 10 days)
- Standard: Net 30
- Extended: Net 45-60 (negotiated)

## SoloManager-Specific Business Rules

### Rule 1: Project Budget Enforcement
```csharp
public bool CanCreateJobTicket(Project project, decimal estimatedCost)
{
    var currentCost = project.JobTickets.Sum(jt => jt.TotalCost);
    var pendingChangeOrders = project.ChangeOrders
        .Where(co => co.Status == "Pending")
        .Sum(co => co.Amount);

    var availableBudget = project.Budget + pendingChangeOrders - currentCost;

    return estimatedCost <= availableBudget;
}
```

### Rule 2: Equipment Double-Booking Prevention
```csharp
public bool IsEquipmentAvailable(int equipmentId, DateTime start, DateTime end)
{
    var existingAssignments = _context.JobTicketEquipment
        .Where(jte => jte.EquipmentId == equipmentId)
        .Where(jte => jte.StartDate < end && jte.EndDate > start)
        .Any();

    return !existingAssignments;
}
```

### Rule 3: Invoice Cannot Exceed PO
```csharp
public bool ValidateInvoiceAmount(PurchaseOrder po, VendorInvoice invoice)
{
    var totalInvoiced = po.Invoices.Sum(i => i.Amount);
    var newTotal = totalInvoiced + invoice.Amount;

    // Allow 10% overage for shipping/taxes
    var maxAllowed = po.Amount * 1.10m;

    return newTotal <= maxAllowed;
}
```

### Rule 4: Change Order Sequence
```csharp
public bool CanInvoiceChangeOrder(ChangeOrder co)
{
    // Must be approved
    if (co.Status != "Approved")
        return false;

    // Must have customer signature
    if (string.IsNullOrEmpty(co.CustomerSignature))
        return false;

    // Cannot invoice before work is complete
    if (co.PercentComplete < 100)
        return false;

    return true;
}
```

## Integration Points

### QuickBooks Integration
**Sync Requirements:**
- Customer master data (bidirectional)
- Vendor master data (bidirectional)
- GL codes (QB â†’ SoloManager)
- Item codes (bidirectional)
- Invoices (SoloManager â†’ QB)
- Payments (QB â†’ SoloManager)

**Sync Frequency:**
- Real-time: Customer/vendor creation
- Hourly: Item codes, GL codes
- Daily: Invoice batch export
- Weekly: Payment reconciliation

### Bill.com Integration
**Purpose:** Vendor bill processing via email

**Workflow:**
```
Email with bill PDF â†’
  OCR extraction â†’
  Vendor matching â†’
  PO matching â†’
  Line item parsing â†’
  3-way match â†’
  Approval routing â†’
  Payment scheduling
```

**Data Extracted:**
- Vendor name
- Invoice number
- Invoice date
- Due date
- Line items (description, quantity, amount)
- Total amount

## Compliance & Regulations

### Certified Payroll (Davis-Bacon)
**Applies To:** Government projects, prevailing wage jobs

**Requirements:**
- Track employee classification (laborer, operator, foreman)
- Pay prevailing wage rates
- Submit weekly certified payroll
- Maintain 3 years of records

### Safety Compliance (OSHA)
**Jobsite Requirements:**
- Equipment operator certifications
- Safety meetings documented
- Incident reporting
- Equipment inspections

### Environmental Compliance
**Permits Required:**
- Grading permits
- Erosion control plans
- Stormwater permits
- Air quality (dust control)

## Reporting Requirements

### Daily Reports
- Equipment utilization
- Labor hours by project
- Fuel consumption
- Safety incidents

### Weekly Reports
- Project status updates
- Equipment maintenance
- Payroll submission
- Invoice aging

### Monthly Reports
- Project profitability (budget vs actual)
- Equipment ROI
- AR aging analysis
- AP cash flow forecast

## Industry Terminology

**AFE**: Authorization for Expenditure - Budget approval
**BCY/LCY**: Bank Cubic Yards / Loose Cubic Yards - Volume measurements
**Cut/Fill**: Excavation / Backfill operations
**Mob/Demob**: Mobilization / Demobilization - Equipment delivery/pickup
**Prevailing Wage**: Government-mandated wage rates
**Retention**: Percentage withheld from payments (typically 5-10%)
**SOV**: Schedule of Values - Breakdown of project costs
**Subgrade**: Prepared surface before paving
**Takeoff**: Quantity estimate from plans
**Unit Price**: Cost per unit (per CY, per LF, per SF)

---

**Version:** 1.0
**Last Updated:** 2025-11-13
**Applies To:** SoloManager Construction Management System
**Related Agents:** construction-domain-expert

