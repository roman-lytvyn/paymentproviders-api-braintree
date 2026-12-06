using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PartialCaptureDetails</c> union: <see cref="TypeName"/> says which type came back.</summary>
public class PartialCaptureDetails
{
	/// <summary>Name of the type that came back.</summary>
	[JsonProperty("__typename")]
	public string? TypeName { get; set; }

	[JsonProperty("parentAuthorization")]
	public Transaction? ParentAuthorization { get; set; }

	[JsonProperty("childCaptures")]
	public List<Transaction>? ChildCaptures { get; set; }

	[JsonProperty("totalAmountAuthorized")]
	public MonetaryAmount? TotalAmountAuthorized { get; set; }
}
