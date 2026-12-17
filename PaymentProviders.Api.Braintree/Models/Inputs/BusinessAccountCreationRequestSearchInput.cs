using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>BusinessAccountCreationRequestSearchInput</c> input.</summary>
public class BusinessAccountCreationRequestSearchInput
{
	[JsonProperty("id")]
	public SearchValueInput? Id { get; set; }

	[JsonProperty("externalId")]
	public SearchValueInput? ExternalId { get; set; }

	[JsonProperty("status")]
	public AccountCreationStatusSearchInput? Status { get; set; }
}
