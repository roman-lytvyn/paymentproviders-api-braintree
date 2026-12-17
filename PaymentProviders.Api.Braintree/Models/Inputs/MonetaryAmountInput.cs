using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MonetaryAmountInput</c> input.</summary>
public class MonetaryAmountInput
{
	[JsonProperty("value")]
	public string? Value { get; set; }

	[JsonProperty("currencyCode")]
	public string? CurrencyCode { get; set; }
}
