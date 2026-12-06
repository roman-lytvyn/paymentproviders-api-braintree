using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchDateInput</c> input.</summary>
public class SearchDateInput
{
	[JsonProperty("greaterThanOrEqualTo")]
	public string? GreaterThanOrEqualTo { get; set; }

	[JsonProperty("lessThanOrEqualTo")]
	public string? LessThanOrEqualTo { get; set; }
}
