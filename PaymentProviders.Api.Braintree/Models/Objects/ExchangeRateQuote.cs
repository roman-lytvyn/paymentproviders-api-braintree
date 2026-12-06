using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ExchangeRateQuote</c> type.</summary>
public class ExchangeRateQuote
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("baseAmount")]
	public MonetaryAmount? BaseAmount { get; set; }

	[JsonProperty("quoteAmount")]
	public MonetaryAmount? QuoteAmount { get; set; }

	[JsonProperty("exchangeRate")]
	public string? ExchangeRate { get; set; }

	[JsonProperty("tradeRate")]
	public string? TradeRate { get; set; }

	[JsonProperty("expiresAt")]
	public string? ExpiresAt { get; set; }

	[JsonProperty("refreshesAt")]
	public string? RefreshesAt { get; set; }
}
