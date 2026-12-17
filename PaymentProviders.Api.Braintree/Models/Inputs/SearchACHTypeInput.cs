using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchACHTypeInput</c> input.</summary>
public class SearchACHTypeInput
{
	[JsonProperty("is")]
	public string? Is { get; set; }

	[JsonProperty("in")]
	public List<string>? In { get; set; }
}
