using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoPaysheetTransactionDetails</c> type.</summary>
public class VenmoPaysheetTransactionDetails
{
	[JsonProperty("subTotalAmount")]
	public string? SubTotalAmount { get; set; }

	[JsonProperty("taxAmount")]
	public string? TaxAmount { get; set; }

	[JsonProperty("discountAmount")]
	public string? DiscountAmount { get; set; }

	[JsonProperty("shippingAmount")]
	public string? ShippingAmount { get; set; }

	[JsonProperty("totalAmount")]
	public string? TotalAmount { get; set; }

	[JsonProperty("venmoPaysheetLineItems")]
	public List<VenmoPaysheetLineItem>? VenmoPaysheetLineItems { get; set; }
}
