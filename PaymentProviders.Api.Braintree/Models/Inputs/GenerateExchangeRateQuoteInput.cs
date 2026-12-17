using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>GenerateExchangeRateQuoteInput</c> input.</summary>
public class GenerateExchangeRateQuoteInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("quotes")]
	public List<ExchangeRateQuoteInput>? Quotes { get; set; }
}
