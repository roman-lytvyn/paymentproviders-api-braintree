namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>DisputeFileEvidenceCategory</c> enum.</summary>
public static class DisputeFileEvidenceCategory
{
	public const string General = "GENERAL";

	public const string LegitPaymentsForSameMerchandise = "LEGIT_PAYMENTS_FOR_SAME_MERCHANDISE";

	public const string MerchantWebsiteOrAppAccess = "MERCHANT_WEBSITE_OR_APP_ACCESS";

	public const string ProfileSetupOrAppAccess = "PROFILE_SETUP_OR_APP_ACCESS";

	public const string ProofOf3dSecure = "PROOF_OF_3D_SECURE";

	public const string ProofOfAuthorizedSigner = "PROOF_OF_AUTHORIZED_SIGNER";

	public const string ProofOfDelivery = "PROOF_OF_DELIVERY";

	public const string ProofOfDeliveryEmpAddress = "PROOF_OF_DELIVERY_EMP_ADDRESS";

	public const string ProofOfPossessionOrUsage = "PROOF_OF_POSSESSION_OR_USAGE";

	public const string SignedDeliveryForm = "SIGNED_DELIVERY_FORM";

	public const string SignedOrderForm = "SIGNED_ORDER_FORM";

	public const string TicketProof = "TICKET_PROOF";
}
