using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VerificationSearchInput</c> input.</summary>
public class VerificationSearchInput
{
	[JsonProperty("id")]
	public SearchValueInput? Id { get; set; }

	[JsonProperty("status")]
	public SearchVerificationStatusInput? Status { get; set; }

	[JsonProperty("createdAt")]
	public SearchTimestampInput? CreatedAt { get; set; }
}
