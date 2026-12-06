using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateTransactionPackageTrackingPayload</c> type.</summary>
public class CreateTransactionPackageTrackingPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("packageTracker")]
	public TransactionPackageTracker? PackageTracker { get; set; }

	[JsonProperty("transaction")]
	public Transaction? Transaction { get; set; }
}
