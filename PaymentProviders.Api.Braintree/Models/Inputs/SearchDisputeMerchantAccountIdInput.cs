using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchDisputeMerchantAccountIdInput</c> input.</summary>
public class SearchDisputeMerchantAccountIdInput
{
	[JsonProperty("is")]
	public string? Is { get; set; }

	[JsonProperty("in")]
	public List<string>? In { get; set; }

	[JsonProperty("isNot")]
	public string? IsNot { get; set; }

	[JsonProperty("startsWith")]
	public string? StartsWith { get; set; }

	[JsonProperty("endsWith")]
	public string? EndsWith { get; set; }

	[JsonProperty("contains")]
	public string? Contains { get; set; }
}
