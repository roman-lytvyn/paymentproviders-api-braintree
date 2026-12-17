namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>ThreeDSecureAuthenticationStatusIndicator</c> enum.</summary>
public static class ThreeDSecureAuthenticationStatusIndicator
{
	public const string AuthenticationRejected = "AUTHENTICATION_REJECTED";

	public const string ChallengeRequiredDecoupledAuthentication = "CHALLENGE_REQUIRED_DECOUPLED_AUTHENTICATION";

	public const string ChallengeRequiredForAuthentication = "CHALLENGE_REQUIRED_FOR_AUTHENTICATION";

	public const string FailedAuthentication = "FAILED_AUTHENTICATION";

	public const string InformationalChallengePreferenceAcknowledged = "INFORMATIONAL_CHALLENGE_PREFERENCE_ACKNOWLEDGED";

	public const string SuccessfulAttemptsTransaction = "SUCCESSFUL_ATTEMPTS_TRANSACTION";

	public const string SuccessfulAuthentication = "SUCCESSFUL_AUTHENTICATION";

	public const string UnableToCompleteAuthentication = "UNABLE_TO_COMPLETE_AUTHENTICATION";
}
