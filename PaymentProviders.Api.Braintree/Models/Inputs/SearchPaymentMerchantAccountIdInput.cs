using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchPaymentMerchantAccountIdInput</c> input.</summary>
public class SearchPaymentMerchantAccountIdInput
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
