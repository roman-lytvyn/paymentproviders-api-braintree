using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>AccountUpdaterDetails</c> type.</summary>
public class AccountUpdaterDetails
{
	[JsonProperty("status")]
	public string? Status { get; set; }
}
