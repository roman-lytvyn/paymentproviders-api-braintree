using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoPaysheetTransactionDetailsInput</c> input.</summary>
public class VenmoPaysheetTransactionDetailsInput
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
	public List<VenmoPaysheetLineItemInput>? VenmoPaysheetLineItems { get; set; }
}
