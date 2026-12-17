using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VerificationDetails</c> union: <see cref="TypeName"/> says which type came back.</summary>
public class VerificationDetails
{
	/// <summary>Name of the type that came back.</summary>
	[JsonProperty("__typename")]
	public string? TypeName { get; set; }

	[JsonProperty("method")]
	public string? Method { get; set; }

	[JsonProperty("verificationDeterminedAt")]
	public string? VerificationDeterminedAt { get; set; }

	[JsonProperty("amount")]
	public MonetaryAmount? Amount { get; set; }
}
