using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchRangeInput</c> input.</summary>
public class SearchRangeInput
{
	[JsonProperty("is")]
	public string? Is { get; set; }

	[JsonProperty("greaterThanOrEqualTo")]
	public string? GreaterThanOrEqualTo { get; set; }

	[JsonProperty("lessThanOrEqualTo")]
	public string? LessThanOrEqualTo { get; set; }
}
