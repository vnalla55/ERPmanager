// ❌ BEFORE: Synchronous controller blocking thread pool
// File: Rogue.API/Controllers/InvoiceController.cs (BEFORE async migration)

using Microsoft.AspNetCore.Mvc;
using Rogue.API.Repository;
using Rogue.Common.Models;

namespace Rogue.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceRepo _invoiceRepo;
        private readonly ILogger<InvoiceController> _logger;

        public InvoiceController(IInvoiceRepo invoiceRepo, ILogger<InvoiceController> logger)
        {
            _invoiceRepo = invoiceRepo;
            _logger = logger;
        }

        /// <summary>
        /// ❌ PROBLEM: Synchronous method blocks thread pool thread
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetInvoice(int id)
        {
            try
            {
                // ❌ BLOCKING: .Result blocks the thread
                var invoice = _invoiceRepo.GetByIdAsync(id).Result;

                if (invoice == null)
                    return NotFound();

                return Ok(invoice);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving invoice {InvoiceId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// ❌ PROBLEM: Synchronous list operation
        /// </summary>
        [HttpGet]
        public IActionResult GetAllInvoices()
        {
            try
            {
                // ❌ BLOCKING: .Result on list operation
                var invoices = _invoiceRepo.GetAllAsync().Result;
                return Ok(invoices);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving invoices");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// ❌ PROBLEM: Synchronous POST with .Wait()
        /// </summary>
        [HttpPost]
        public IActionResult CreateInvoice([FromBody] Invoice invoice)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // ❌ BLOCKING: .Wait() blocks thread pool
                _invoiceRepo.AddAsync(invoice).Wait();

                return CreatedAtAction(nameof(GetInvoice), new { id = invoice.Id }, invoice);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}

/*
PERFORMANCE IMPACT:
- Each request blocks 1 thread from thread pool
- With 100 thread pool max, only 40-50 concurrent users supported
- Thread pool starvation under load
- Response time degrades significantly (500ms → 3s+)
*/
