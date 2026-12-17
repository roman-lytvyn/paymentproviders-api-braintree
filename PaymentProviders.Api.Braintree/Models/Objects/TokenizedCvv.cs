using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizedCvv</c> type.</summary>
public class TokenizedCvv
{
	[JsonProperty("id")]
	public string? Id { get; set; }
}
