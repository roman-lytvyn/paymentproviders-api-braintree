using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CustomActionsPaymentMethodInput</c> input.</summary>
public class CustomActionsPaymentMethodInput
{
	[JsonProperty("actionName")]
	public string? ActionName { get; set; }

	[JsonProperty("fields")]
	public List<CustomActionsPaymentMethodFieldInput>? Fields { get; set; }
}
