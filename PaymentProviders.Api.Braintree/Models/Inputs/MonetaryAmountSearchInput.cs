using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MonetaryAmountSearchInput</c> input.</summary>
public class MonetaryAmountSearchInput
{
	[JsonProperty("value")]
	public SearchRangeInput? Value { get; set; }

	[JsonProperty("currencyCode")]
	public SearchTextInput? CurrencyCode { get; set; }
}
