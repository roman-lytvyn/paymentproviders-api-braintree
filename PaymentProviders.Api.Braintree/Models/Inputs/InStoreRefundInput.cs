using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreRefundInput</c> input.</summary>
public class InStoreRefundInput
{
	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("orderId")]
	public string? OrderId { get; set; }

	[JsonProperty("customFields")]
	public List<CustomFieldInput>? CustomFields { get; set; }

	[JsonProperty("descriptor")]
	public TransactionDescriptorInput? Descriptor { get; set; }
}
