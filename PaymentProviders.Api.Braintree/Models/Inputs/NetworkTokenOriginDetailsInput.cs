using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>NetworkTokenOriginDetailsInput</c> input.</summary>
public class NetworkTokenOriginDetailsInput
{
	[JsonProperty("origin")]
	public string? Origin { get; set; }

	[JsonProperty("sourceCardDescription")]
	public string? SourceCardDescription { get; set; }

	[JsonProperty("sourceCardLast4")]
	public string? SourceCardLast4 { get; set; }

	[JsonProperty("sourceCardType")]
	public string? SourceCardType { get; set; }

	[JsonProperty("tokenRequestorId")]
	public string? TokenRequestorId { get; set; }

	[JsonProperty("transactionId")]
	public string? TransactionId { get; set; }
}
