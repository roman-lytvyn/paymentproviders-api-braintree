using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CustomActionsPaymentMethodFieldInput</c> input.</summary>
public class CustomActionsPaymentMethodFieldInput
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("value")]
	public string? Value { get; set; }

	[JsonProperty("displayValue")]
	public string? DisplayValue { get; set; }
}
