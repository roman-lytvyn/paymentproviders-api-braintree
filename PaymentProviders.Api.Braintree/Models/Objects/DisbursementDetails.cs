using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisbursementDetails</c> type.</summary>
public class DisbursementDetails
{
	[JsonProperty("date")]
	public string? Date { get; set; }

	[JsonProperty("amount")]
	public MonetaryAmount? Amount { get; set; }

	[JsonProperty("exchangeRate")]
	public string? ExchangeRate { get; set; }

	[JsonProperty("fundsHeld")]
	public bool? FundsHeld { get; set; }
}
