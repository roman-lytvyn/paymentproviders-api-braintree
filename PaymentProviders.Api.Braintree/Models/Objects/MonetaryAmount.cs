using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MonetaryAmount</c> type.</summary>
public class MonetaryAmount
{
	[JsonProperty("value")]
	public string? Value { get; set; }

	[JsonProperty("currencyCode")]
	public string? CurrencyCode { get; set; }
}
