using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ExchangeRateQuoteInput</c> input.</summary>
public class ExchangeRateQuoteInput
{
	[JsonProperty("baseCurrency")]
	public string? BaseCurrency { get; set; }

	[JsonProperty("quoteCurrency")]
	public string? QuoteCurrency { get; set; }

	[JsonProperty("baseAmount")]
	public string? BaseAmount { get; set; }

	[JsonProperty("markup")]
	public string? Markup { get; set; }
}
