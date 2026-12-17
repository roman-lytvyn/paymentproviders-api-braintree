using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UsBankAccountAchMandate</c> type.</summary>
public class UsBankAccountAchMandate
{
	[JsonProperty("acceptedAt")]
	public string? AcceptedAt { get; set; }
}
