using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecureLookupData</c> type.</summary>
public class ThreeDSecureLookupData
{
	[JsonProperty("acsUrl")]
	public string? AcsUrl { get; set; }

	[JsonProperty("authenticationId")]
	public string? AuthenticationId { get; set; }

	[JsonProperty("version")]
	public string? Version { get; set; }

	[JsonProperty("pareq")]
	public string? Pareq { get; set; }

	[JsonProperty("md")]
	public string? Md { get; set; }

	[JsonProperty("termUrl")]
	public string? TermUrl { get; set; }

	[JsonProperty("transactionId")]
	public string? TransactionId { get; set; }
}
