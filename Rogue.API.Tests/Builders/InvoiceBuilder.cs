using System;
using System.Collections.Generic;
using Rogue.Common.DBModels;

namespace Rogue.API.Tests.Builders
{
    /// <summary>
    /// Fluent builder for Invoice entities with sensible defaults.
    /// Supports building invoices with line items via InvoiceDetailBuilder.
    /// 
    /// Example:
    ///   var invoice = new InvoiceBuilder()
    ///     .WithInvoiceNo("INV-2024-001")
    ///     .WithLineItem(new InvoiceDetailBuilder().Build())
    ///     .Build();
    /// </summary>
    public class InvoiceBuilder
    {
        private Guid _invoiceId = Guid.NewGuid();
        private string _invoiceNo = "INV-001";
        private DateTime _invoiceDate = DateTime.Now;
        private DateTime? _openInvoiceDate = DateTime.Now;
        private DateTime? _dueDate = DateTime.Now.AddDays(30);
        private string _terms = "Net 30";
        private long _customerId = 1L;
        private int _paidStatus = 0; // Unpaid
        private DateTime? _paymentDate = null;
        private decimal _subTotal = 1000.00m;
        private decimal _totalTax = 100.00m;
        private decimal _grandTotal = 1100.00m;
        private decimal _amountDueTotal = 1100.00m;
        private Guid _createdBy = Guid.NewGuid();
        private List<InvoiceDetail> _lineItems = new List<InvoiceDetail>();

        public InvoiceBuilder()
        {
        }

        public InvoiceBuilder WithInvoiceId(Guid invoiceId)
        {
            _invoiceId = invoiceId;
            return this;
        }

        public InvoiceBuilder WithInvoiceNo(string invoiceNo)
        {
            _invoiceNo = invoiceNo;
            return this;
        }

        public InvoiceBuilder WithInvoiceDate(DateTime invoiceDate)
        {
            _invoiceDate = invoiceDate;
            return this;
        }

        public InvoiceBuilder WithDueDate(DateTime? dueDate)
        {
            _dueDate = dueDate;
            return this;
        }

        public InvoiceBuilder WithTerms(string terms)
        {
            _terms = terms;
            return this;
        }

        public InvoiceBuilder WithCustomerId(long customerId)
        {
            _customerId = customerId;
            return this;
        }

        /// <summary>Set payment status. 0=Unpaid, 1=Paid, 2=Partial. Defaults to 0.</summary>
        public InvoiceBuilder WithPaidStatus(int status)
        {
            _paidStatus = status;
            return this;
        }

        public InvoiceBuilder WithPaymentDate(DateTime? paymentDate)
        {
            _paymentDate = paymentDate;
            return this;
        }

        /// <summary>Set subtotal amount. Defaults to $1000.</summary>
        public InvoiceBuilder WithSubTotal(decimal subTotal)
        {
            _subTotal = subTotal;
            return this;
        }

        /// <summary>Set total tax amount. Defaults to $100.</summary>
        public InvoiceBuilder WithTotalTax(decimal totalTax)
        {
            _totalTax = totalTax;
            return this;
        }

        /// <summary>Set grand total (subtotal + tax). Defaults to $1100.</summary>
        public InvoiceBuilder WithGrandTotal(decimal grandTotal)
        {
            _grandTotal = grandTotal;
            return this;
        }

        /// <summary>Set amount due (unpaid portion). Defaults to $1100.</summary>
        public InvoiceBuilder WithAmountDueTotal(decimal amountDue)
        {
            _amountDueTotal = amountDue;
            return this;
        }

        /// <summary>Add a line item to the invoice.</summary>
        public InvoiceBuilder WithLineItem(InvoiceDetail lineItem)
        {
            if (lineItem.InvoiceId == Guid.Empty)
            {
                lineItem.InvoiceId = _invoiceId;
            }
            _lineItems.Add(lineItem);
            return this;
        }

        /// <summary>Add a line item using a builder.</summary>
        public InvoiceBuilder WithLineItem(InvoiceDetailBuilder lineItemBuilder)
        {
            var lineItem = lineItemBuilder.Build();
            return WithLineItem(lineItem);
        }

        /// <summary>Add multiple line items.</summary>
        public InvoiceBuilder WithLineItems(List<InvoiceDetail> lineItems)
        {
            _lineItems.Clear();
            foreach (var item in lineItems)
            {
                if (item.InvoiceId == Guid.Empty)
                {
                    item.InvoiceId = _invoiceId;
                }
                _lineItems.Add(item);
            }
            return this;
        }

        public InvoiceBuilder WithCreatedBy(Guid createdBy)
        {
            _createdBy = createdBy;
            return this;
        }

        /// <summary>Mark invoice as paid. Sets PaidStatus=1, PaymentDate=Now, AmountDue=0.</summary>
        public InvoiceBuilder AsPaid()
        {
            _paidStatus = 1;
            _paymentDate = DateTime.Now;
            _amountDueTotal = 0m;
            return this;
        }

        /// <summary>Mark invoice as partially paid.</summary>
        public InvoiceBuilder AsPartiallyPaid()
        {
            _paidStatus = 2;
            _paymentDate = DateTime.Now;
            return this;
        }

        public Invoice Build()
        {
            if (string.IsNullOrWhiteSpace(_invoiceNo))
                throw new InvalidOperationException("InvoiceNo is required");

            if (_customerId <= 0)
                throw new InvalidOperationException("CustomerId must be greater than 0");

            if (_grandTotal < 0)
                throw new InvalidOperationException("GrandTotal cannot be negative");

            return new Invoice
            {
                InvoiceId = _invoiceId,
                InvoiceNo = _invoiceNo,
                InvoiceDate = _invoiceDate,
                OpenTicketDate = _invoiceDate,
                OpenInvoiceDate = _openInvoiceDate,
                DueDate = _dueDate,
                Terms = _terms,
                CustomerId = _customerId,
                PaidStatus = _paidStatus,
                PaymentDate = _paymentDate,
                SubTotal = _subTotal,
                TotalTax = _totalTax,
                GrandTotal = _grandTotal,
                AmountDueTotal = _amountDueTotal,
                CreatedBy = _createdBy,
                CreatedDate = DateTime.Now,
                UpdatedBy = null,
                UpdatedDate = null
            };
        }
    }

    /// <summary>
    /// Fluent builder for InvoiceDetail (line items) with sensible defaults.
    /// Used in combination with InvoiceBuilder for complete invoice data.
    /// 
    /// Example:
    ///   var lineItem = new InvoiceDetailBuilder()
    ///     .WithItem("Equipment Rental")
    ///     .WithQty(5)
    ///     .WithRate(100.00m)
    ///     .Build();
    /// </summary>
    public class InvoiceDetailBuilder
    {
        private Guid _invoiceDetailId = Guid.NewGuid();
        private Guid _invoiceId = Guid.Empty;
        private string _item = "Service";
        private string _description = "Standard service";
        private DateTime? _serviceDate = DateTime.Now;
        private int _qty = 1;
        private decimal _rate = 100.00m;
        private decimal _amount = 100.00m;
        private Guid? _jobTicketId = null;

        public InvoiceDetailBuilder()
        {
        }

        public InvoiceDetailBuilder WithInvoiceDetailId(Guid id)
        {
            _invoiceDetailId = id;
            return this;
        }

        public InvoiceDetailBuilder WithInvoiceId(Guid invoiceId)
        {
            _invoiceId = invoiceId;
            return this;
        }

        public InvoiceDetailBuilder WithItem(string item)
        {
            _item = item;
            return this;
        }

        public InvoiceDetailBuilder WithDescription(string description)
        {
            _description = description;
            return this;
        }

        public InvoiceDetailBuilder WithServiceDate(DateTime? serviceDate)
        {
            _serviceDate = serviceDate;
            return this;
        }

        public InvoiceDetailBuilder WithQty(int qty)
        {
            _qty = qty;
            return this;
        }

        public InvoiceDetailBuilder WithRate(decimal rate)
        {
            _rate = rate;
            return this;
        }

        public InvoiceDetailBuilder WithAmount(decimal amount)
        {
            _amount = amount;
            return this;
        }

        public InvoiceDetailBuilder WithJobTicketId(Guid? jobTicketId)
        {
            _jobTicketId = jobTicketId;
            return this;
        }

        public InvoiceDetail Build()
        {
            if (string.IsNullOrWhiteSpace(_item))
                throw new InvalidOperationException("Item is required");

            if (_qty <= 0)
                throw new InvalidOperationException("Qty must be greater than 0");

            if (_rate < 0)
                throw new InvalidOperationException("Rate cannot be negative");

            if (_amount < 0)
                throw new InvalidOperationException("Amount cannot be negative");

            return new InvoiceDetail
            {
                InvoiceDetailId = _invoiceDetailId,
                InvoiceId = _invoiceId,
                Item = _item,
                Description = _description,
                ServiceDate = _serviceDate,
                Qty = _qty,
                Rate = _rate,
                Amount = _amount,
                JobTicketId = _jobTicketId
            };
        }
    }
}
