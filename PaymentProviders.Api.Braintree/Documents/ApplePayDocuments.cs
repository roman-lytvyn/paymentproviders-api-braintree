namespace PaymentProviders.Api.Braintree.Documents;

internal static class ApplePayDocuments
{
	public const string RegisterApplePayDomains = "mutation RegisterApplePayDomains($input: RegisterApplePayDomainsInput!) { registerApplePayDomains(input: $input)";

	public const string RegisterApplePayDomainsSelection =
		@"clientMutationId";

	public const string UnregisterApplePayDomain = "mutation UnregisterApplePayDomain($input: UnregisterApplePayDomainInput!) { unregisterApplePayDomain(input: $input)";

	public const string UnregisterApplePayDomainSelection =
		@"clientMutationId";

	public const string ApplePayRegisteredDomains = "query ApplePayRegisteredDomains { applePayRegisteredDomains";

	public const string ApplePayRegisteredDomainsSelection =
		@"registeredDomains";

	public const string TokenizeApplePayCard = "mutation TokenizeApplePayCard($input: TokenizeApplePayCardInput!) { tokenizeApplePayCard(input: $input)";

	public const string TokenizeApplePayCardSelection =
		@"clientMutationId
paymentMethod {
  id
  legacyId
  usage
  createdAt
  details {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalAccountDetails {
      billingAgreementId
      email
      phone
      payerId
      firstName
      lastName
      cobrandedCardLabel
      limitedUseOrderId
      fundingSourceDescription
      vaultedBillingAgreementId
    }
    ... on SamsungPayCardDetails {
      brand
      brandCode
      bin
      sourceCardLast4
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on SEPADirectDebitAccountDetails {
      merchantOrPartnerCustomerId
      last4
      bankReferenceToken
      mandateType
    }
  }
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
}
type";

	public const string CreateApplePayWebSession = "mutation CreateApplePayWebSession($input: CreateApplePayWebSessionInput!) { createApplePayWebSession(input: $input)";

	public const string CreateApplePayWebSessionSelection =
		@"clientMutationId
merchantSessionIdentifier";
}
