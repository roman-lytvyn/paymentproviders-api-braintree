using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeCustomActionsPaymentMethodInput</c> input.</summary>
public class TokenizeCustomActionsPaymentMethodInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("customActionsPaymentMethod")]
	public CustomActionsPaymentMethodInput? CustomActionsPaymentMethod { get; set; }
}
