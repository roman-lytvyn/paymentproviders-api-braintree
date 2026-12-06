using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchTransactionStatusInput</c> input.</summary>
public class SearchTransactionStatusInput
{
	[JsonProperty("is")]
	public string? Is { get; set; }

	[JsonProperty("in")]
	public List<string>? In { get; set; }
}
