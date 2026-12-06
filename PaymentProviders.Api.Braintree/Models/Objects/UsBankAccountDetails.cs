using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UsBankAccountDetails</c> type.</summary>
public class UsBankAccountDetails
{
	[JsonProperty("accountholderName")]
	public string? AccountholderName { get; set; }

	[JsonProperty("accountType")]
	public string? AccountType { get; set; }

	[JsonProperty("ownershipType")]
	public string? OwnershipType { get; set; }

	[JsonProperty("bankName")]
	public string? BankName { get; set; }

	[JsonProperty("last4")]
	public string? Last4 { get; set; }

	[JsonProperty("routingNumber")]
	public string? RoutingNumber { get; set; }

	[JsonProperty("verified")]
	public bool? Verified { get; set; }

	[JsonProperty("achMandate")]
	public UsBankAccountAchMandate? AchMandate { get; set; }
}
