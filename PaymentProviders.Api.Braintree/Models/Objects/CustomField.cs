using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CustomField</c> type.</summary>
public class CustomField
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("value")]
	public string? Value { get; set; }
}
