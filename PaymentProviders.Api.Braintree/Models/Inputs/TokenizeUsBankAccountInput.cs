using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeUsBankAccountInput</c> input.</summary>
public class TokenizeUsBankAccountInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("usBankAccount")]
	public UsBankAccountInput? UsBankAccount { get; set; }
}
