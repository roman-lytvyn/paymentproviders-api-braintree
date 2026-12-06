using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RefundInput</c> input.</summary>
public class RefundInput
{
	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("orderId")]
	public string? OrderId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("surchargeAmount")]
	public string? SurchargeAmount { get; set; }

	[JsonProperty("lineItems")]
	public List<TransactionLineItemInput>? LineItems { get; set; }
}
