using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchValueInput</c> input.</summary>
public class SearchValueInput
{
	[JsonProperty("is")]
	public string? Is { get; set; }

	[JsonProperty("in")]
	public List<string>? In { get; set; }
}
