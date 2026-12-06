using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalTransactionRiskContextDataFieldInput</c> input.</summary>
public class PayPalTransactionRiskContextDataFieldInput
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("value")]
	public string? Value { get; set; }
}
