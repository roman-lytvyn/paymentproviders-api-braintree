namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>ThreeDSecureAuthenticationStatus</c> enum.</summary>
public static class ThreeDSecureAuthenticationStatus
{
	public const string AuthenticateAttemptSuccessful = "AUTHENTICATE_ATTEMPT_SUCCESSFUL";

	public const string AuthenticateError = "AUTHENTICATE_ERROR";

	public const string AuthenticateFailed = "AUTHENTICATE_FAILED";

	public const string AuthenticateFailedAcsError = "AUTHENTICATE_FAILED_ACS_ERROR";

	public const string AuthenticateFrictionlessFailed = "AUTHENTICATE_FRICTIONLESS_FAILED";

	public const string AuthenticateRejected = "AUTHENTICATE_REJECTED";

	public const string AuthenticateSuccessful = "AUTHENTICATE_SUCCESSFUL";

	public const string AuthenticateUnableToAuthenticate = "AUTHENTICATE_UNABLE_TO_AUTHENTICATE";

	public const string AuthenticationUnavailable = "AUTHENTICATION_UNAVAILABLE";

	public const string ChallengeRequired = "CHALLENGE_REQUIRED";

	public const string DataOnlySuccessful = "DATA_ONLY_SUCCESSFUL";

	public const string ExemptionLowValueSuccessful = "EXEMPTION_LOW_VALUE_SUCCESSFUL";

	public const string ExemptionTraSuccessful = "EXEMPTION_TRA_SUCCESSFUL";

	public const string LookupBypassed = "LOOKUP_BYPASSED";

	public const string LookupCardError = "LOOKUP_CARD_ERROR";

	public const string LookupError = "LOOKUP_ERROR";

	public const string LookupFailedAcsError = "LOOKUP_FAILED_ACS_ERROR";

	public const string LookupNotEnrolled = "LOOKUP_NOT_ENROLLED";

	public const string LookupServerError = "LOOKUP_SERVER_ERROR";

	public const string MpiServerError = "MPI_SERVER_ERROR";

	public const string SkippedDueToRule = "SKIPPED_DUE_TO_RULE";

	public const string SkippedDueToSmartAuthentication = "SKIPPED_DUE_TO_SMART_AUTHENTICATION";

	public const string UnsupportedAccountType = "UNSUPPORTED_ACCOUNT_TYPE";

	public const string UnsupportedCard = "UNSUPPORTED_CARD";

	public const string UnsupportedThreeDSecureVersion = "UNSUPPORTED_THREE_D_SECURE_VERSION";
}
