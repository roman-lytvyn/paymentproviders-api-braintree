namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>PayPalOrderStatus</c> enum.</summary>
public static class PayPalOrderStatus
{
	public const string Approved = "APPROVED";

	public const string Completed = "COMPLETED";

	public const string Created = "CREATED";

	public const string PartiallyCompleted = "PARTIALLY_COMPLETED";

	public const string PayerActionRequired = "PAYER_ACTION_REQUIRED";

	public const string PendingApproval = "PENDING_APPROVAL";

	public const string Saved = "SAVED";

	public const string Voided = "VOIDED";
}
