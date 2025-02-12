using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class CustomerQB
    {
        [Key]
        public long CustomerId { get; set; }

        public string CustomerName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string ZipCode { get; set; }

        public bool? OvertimeRateEnabled { get; set; }

        public decimal? OvertimeRate { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public int? Status { get; set; }

        public string FaxNumber { get; set; }

        public int? CustomerSalesTaxTypeId { get; set; }

        public Guid? CustomTaxRatesId { get; set; }

        public long? StateId { get; set; }

        public long? CountyId { get; set; }

        public long? CityId { get; set; }

        public bool? IsShowUOMStartEndDateInInvoice { get; set; }

        public int? InvoiceFileTypeId { get; set; }

        public Guid? PaymentCycleId { get; set; }

        public bool? Taxable { get; set; }

        public int? BillAddrId { get; set; }

        public string BillAddrLine1 { get; set; }

        public string BillAddrLine2 { get; set; }

        public string BillAddrLine3 { get; set; }

        public string BillAddrLine4 { get; set; }

        public string BillAddrLine5 { get; set; }

        public string BillAddrCity { get; set; }

        public string BillAddrCountry { get; set; }

        public string BillAddrCountryCode { get; set; }

        public string BillAddrCounty { get; set; }

        public string BillAddrCountrySubDivisionCode { get; set; }

        public string BillAddrPostalCode { get; set; }

        public string BillAddrPostalCodeSuffix { get; set; }

        public string BillAddrLat { get; set; }

        public string BillAddrLong { get; set; }

        public string BillAddrTag { get; set; }

        public string BillAddrNote { get; set; }

        public int? ShipAddrId { get; set; }

        public string ShipAddrLine1 { get; set; }

        public string ShipAddrLine2 { get; set; }

        public string ShipAddrLine3 { get; set; }

        public string ShipAddrLine4 { get; set; }

        public string ShipAddrLine5 { get; set; }

        public string ShipAddrCity { get; set; }

        public string ShipAddrCountry { get; set; }

        public string ShipAddrCountryCode { get; set; }

        public string ShipAddrCounty { get; set; }

        public string ShipAddrCountrySubDivisionCode { get; set; }

        public string ShipAddrPostalCode { get; set; }

        public string ShipAddrPostalCodeSuffix { get; set; }

        public string ShipAddrLat { get; set; }

        public string ShipAddrLong { get; set; }

        public string ShipAddrTag { get; set; }

        public string ShipAddrNote { get; set; }

        public int? OtherAddrId { get; set; }

        public string OtherAddrLine1 { get; set; }

        public string OtherAddrLine2 { get; set; }

        public string OtherAddrLine3 { get; set; }

        public string OtherAddrLine4 { get; set; }

        public string OtherAddrLine5 { get; set; }

        public string OtherAddrCity { get; set; }

        public string OtherAddrCountry { get; set; }

        public string OtherAddrCountryCode { get; set; }

        public string OtherAddrCounty { get; set; }

        public string OtherAddrCountrySubDivisionCode { get; set; }

        public string OtherAddrPostalCode { get; set; }

        public string OtherAddrPostalCodeSuffix { get; set; }

        public string OtherAddrLat { get; set; }

        public string OtherAddrLong { get; set; }

        public string OtherAddrTag { get; set; }

        public string OtherAddrNote { get; set; }

        public string ContactName { get; set; }

        public string AltContactName { get; set; }

        public string Notes { get; set; }

        public bool? Job { get; set; }

        public bool? BillWithParent { get; set; }

        public string RootCustomerName { get; set; }

        public string RootCustomerId { get; set; }

        public string ParentName { get; set; }

        public string ParentId { get; set; }

        public string CustomerTypeName { get; set; }

        public string CustomerTypeId { get; set; }

        public string SalesTermName { get; set; }

        public string SalesTermId { get; set; }

        public string SalesRepName { get; set; }

        public string SalesRepId { get; set; }

        public string PriceLevelName { get; set; }

        public string PriceLevelId { get; set; }

        public decimal? Balance { get; set; }

        public decimal? BalanceWithJobs { get; set; }

        public string AcctNum { get; set; }

        public string CurrencyName { get; set; }

        public string CurrencyId { get; set; }

        public string PreferredDeliveryMethod { get; set; }

        public string ResaleNum { get; set; }

        public string SecondaryTaxIdentifier { get; set; }

        public string ARAccountName { get; set; }

        public string ARAccountId { get; set; }

        public string PrimaryTaxIdentifier { get; set; }

        public string TaxExemptionReasonId { get; set; }

        public bool? IsProject { get; set; }

        public string BusinessNumber { get; set; }

        public string GSTRegistrationType { get; set; }

        public string ClientCompanyId { get; set; }

        public string ClientEntityId { get; set; }

        public string Source { get; set; }

        public string TaxRegime { get; set; }

        public string GivenName { get; set; }

        public string GSTIN { get; set; }

        public string MiddleName { get; set; }

        public string FamilyName { get; set; }

        public string Suffix { get; set; }

        public string FullyQualifiedName { get; set; }

        public string CompanyName { get; set; }

        public string DisplayName { get; set; }

        public string PrintOnCheckName { get; set; }

        public string UserId { get; set; }

        public bool? Active { get; set; }

        public string V4IDPseudonym { get; set; }

        public string PrimaryPhoneId { get; set; }

        public string PrimaryPhoneNo { get; set; }

        public string AlternatePhoneId { get; set; }

        public string AlternatePhoneNo { get; set; }

        public string WebAddr { get; set; }

        public string DefaultTaxCodeName { get; set; }

        public string DefaultTaxCodeId { get; set; }

        public string QuickBookId { get; set; }

    }
}
