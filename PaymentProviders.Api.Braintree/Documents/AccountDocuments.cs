namespace PaymentProviders.Api.Braintree.Documents;

internal static class AccountDocuments
{
	public const string Ping = "query Ping { ping }";

	public const string Viewer = "query Viewer { viewer";

	public const string ViewerSelection =
		@"user {
  id
  email
  status
  name
  roles {
    id
    name
    isAccountAdmin
  }
}
merchant {
  id
  status
  companyName
  website
  timezone
  countryName
}
rights {
  name
}";

	public const string ClientConfiguration = "query ClientConfiguration { clientConfiguration";

	public const string ClientConfigurationSelection =
		@"applePay {
  status
  countryCode
  currencyCode
  merchantIdentifier
  supportedCardBrands
}
applePayWeb {
  countryCode
  currencyCode
  merchantIdentifier
  supportedCardBrands
}
assetsUrl
creditCard {
  supportedCardBrands
  challenges
  threeDSecure {
    cardinalAuthenticationJWT
    cardinalSongbirdUrl
    cardinalSongbirdIdentityHash
  }
  fraudDataCollectionEnabled
}
environment
fastlane {
  enabled
  tokensOnDemand {
    enabled
  }
}
fraudProvider {
  merchantId
  name
}
googlePay {
  countryCode
  displayName
  environment
  paypalClientId
  supportedCardBrands
}
masterpass {
  merchantCheckoutId
  supportedCardBrands
}
merchantId
paypal {
  displayName
  clientId
  assetsUrl
  environment
  unvettedMerchant
  braintreeClientId
  billingAgreementsEnabled
  merchantAccountId
  currencyCode
  payeeEmail
}
unionPay {
  merchantAccountId
}
usBankAccount {
  routeId
}
venmo {
  merchantId
  accessToken
  environment
  enrichedCustomerDataEnabled
}
metaCheckout {
  partnerId
  partnerMerchantId
  supportedContainers
  acquirerCountryCode
}
challenges
openBanking {
  businessNames
  allowListedDomains
  profileId
}";

	public const string IdsFromLegacyIds = "query IdsFromLegacyIds($input: IdsFromLegacyIdsInput!) { idsFromLegacyIds(input: $input) }";

	public const string Roles = "query Roles($input: RoleSearchInput!, $first: Int, $after: String) { roles(input: $input, first: $first, after: $after)";

	public const string RolesSelection =
		@"edges {
  cursor
  node {
    id
    name
    isAccountAdmin
    rights {
      name
    }
  }
}
pageInfo {
  hasNextPage
  hasPreviousPage
  startCursor
  endCursor
}";

	public const string BusinessAccountCreationRequests = "query BusinessAccountCreationRequests($input: BusinessAccountCreationRequestSearchInput!, $first: Int, $after: String) { businessAccountCreationRequests(input: $input, first: $first, after: $after)";

	public const string BusinessAccountCreationRequestsSelection =
		@"edges {
  cursor
  node {
    id
    merchantAccount {
      id
      currencyCode
      dbaName
      externalId
      status
      isDefault
      paypalAccount {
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
      hyperwalletAccount {
        userId
      }
      venmoAccount {
        username
        venmoUserId
      }
      capabilities {
        supportsPublicDescriptors
      }
      accountType
    }
    creationStatus
    completedAt
    submittedAt
  }
}
pageInfo {
  hasNextPage
  hasPreviousPage
  startCursor
  endCursor
}";
}
