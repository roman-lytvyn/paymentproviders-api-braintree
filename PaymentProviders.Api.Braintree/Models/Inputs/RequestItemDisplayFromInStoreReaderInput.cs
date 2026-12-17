using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RequestItemDisplayFromInStoreReaderInput</c> input.</summary>
public class RequestItemDisplayFromInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("readerId")]
	public string? ReaderId { get; set; }

	[JsonProperty("displayItems")]
	public List<InStoreDisplayItemInput>? DisplayItems { get; set; }

	[JsonProperty("tax")]
	public string? Tax { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("discountAmount")]
	public string? DiscountAmount { get; set; }
}
