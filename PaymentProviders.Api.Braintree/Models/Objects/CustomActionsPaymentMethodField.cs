using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CustomActionsPaymentMethodField</c> type.</summary>
public class CustomActionsPaymentMethodField
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("displayValue")]
	public string? DisplayValue { get; set; }
}
