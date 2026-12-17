using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>FraudProtectionCustomFieldInput</c> input.</summary>
public class FraudProtectionCustomFieldInput
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("value")]
	public string? Value { get; set; }
}
