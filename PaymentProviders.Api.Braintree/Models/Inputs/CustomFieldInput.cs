using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CustomFieldInput</c> input.</summary>
public class CustomFieldInput
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("value")]
	public string? Value { get; set; }
}
