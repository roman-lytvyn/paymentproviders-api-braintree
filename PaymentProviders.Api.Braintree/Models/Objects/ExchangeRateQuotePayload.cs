using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ExchangeRateQuotePayload</c> type.</summary>
public class ExchangeRateQuotePayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("quotes")]
	public List<ExchangeRateQuote>? Quotes { get; set; }
}
