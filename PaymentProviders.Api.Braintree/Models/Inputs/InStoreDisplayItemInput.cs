using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreDisplayItemInput</c> input.</summary>
public class InStoreDisplayItemInput
{
	[JsonProperty("kind")]
	public string? Kind { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("quantity")]
	public decimal? Quantity { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }
}
