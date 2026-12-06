using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UsBankAccountInput</c> input.</summary>
public class UsBankAccountInput
{
	[JsonProperty("accountNumber")]
	public string? AccountNumber { get; set; }

	[JsonProperty("routingNumber")]
	public string? RoutingNumber { get; set; }

	[JsonProperty("accountType")]
	public string? AccountType { get; set; }

	[JsonProperty("businessOwner")]
	public UsBankAccountBusinessOwnerInput? BusinessOwner { get; set; }

	[JsonProperty("individualOwner")]
	public UsBankAccountIndividualOwnerInput? IndividualOwner { get; set; }

	[JsonProperty("billingAddress")]
	public UsBankAccountBillingAddressInput? BillingAddress { get; set; }

	[JsonProperty("achMandate")]
	public string? AchMandate { get; set; }
}
