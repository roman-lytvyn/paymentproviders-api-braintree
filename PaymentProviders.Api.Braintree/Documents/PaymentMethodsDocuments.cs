namespace PaymentProviders.Api.Braintree.Documents;

internal static class PaymentMethodsDocuments
{
	public const string VaultPaymentMethod = "mutation VaultPaymentMethod($input: VaultPaymentMethodInput!) { vaultPaymentMethod(input: $input)";

	public const string VaultPaymentMethodSelection =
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
verification {
  id
  legacyId
  paymentMethodSnapshot {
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
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  merchantAccountId
  status
  processorResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    additionalInformation
    mastercardTransactionLinkId
  }
  networkResponse {
    code
    message
  }
  createdAt
  gatewayRejectionReason
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  paymentMethodVerificationDetails {
    __typename
    ... on UsBankAccountVerificationDetails {
      method
      verificationDeterminedAt
    }
  }
}";

	public const string VaultCreditCard = "mutation VaultCreditCard($input: VaultCreditCardInput!) { vaultCreditCard(input: $input)";

	public const string VaultCreditCardSelection =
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
verification {
  id
  legacyId
  paymentMethodSnapshot {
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
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  merchantAccountId
  status
  processorResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    additionalInformation
    mastercardTransactionLinkId
  }
  networkResponse {
    code
    message
  }
  createdAt
  gatewayRejectionReason
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  paymentMethodVerificationDetails {
    __typename
    ... on UsBankAccountVerificationDetails {
      method
      verificationDeterminedAt
    }
  }
}";

	public const string VerifyPaymentMethod = "mutation VerifyPaymentMethod($input: VerifyPaymentMethodInput!) { verifyPaymentMethod(input: $input)";

	public const string VerifyPaymentMethodSelection =
		@"clientMutationId
verification {
  id
  legacyId
  paymentMethodSnapshot {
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
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  merchantAccountId
  status
  processorResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    additionalInformation
    mastercardTransactionLinkId
  }
  networkResponse {
    code
    message
  }
  createdAt
  gatewayRejectionReason
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  paymentMethodVerificationDetails {
    __typename
    ... on UsBankAccountVerificationDetails {
      method
      verificationDeterminedAt
    }
  }
}";

	public const string VerifyCreditCard = "mutation VerifyCreditCard($input: VerifyCreditCardInput!) { verifyCreditCard(input: $input)";

	public const string VerifyCreditCardSelection =
		@"clientMutationId
verification {
  id
  legacyId
  paymentMethodSnapshot {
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
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  merchantAccountId
  status
  processorResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    additionalInformation
    mastercardTransactionLinkId
  }
  networkResponse {
    code
    message
  }
  createdAt
  gatewayRejectionReason
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  paymentMethodVerificationDetails {
    __typename
    ... on UsBankAccountVerificationDetails {
      method
      verificationDeterminedAt
    }
  }
}";

	public const string DeletePaymentMethodFromVault = "mutation DeletePaymentMethodFromVault($input: DeletePaymentMethodFromVaultInput!) { deletePaymentMethodFromVault(input: $input)";

	public const string DeletePaymentMethodFromVaultSelection =
		@"clientMutationId";

	public const string TokenizeCustomActionsPaymentMethod = "mutation TokenizeCustomActionsPaymentMethod($input: TokenizeCustomActionsPaymentMethodInput!) { tokenizeCustomActionsPaymentMethod(input: $input)";

	public const string TokenizeCustomActionsPaymentMethodSelection =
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
}";

	public const string TokenizeCreditCard = "mutation TokenizeCreditCard($input: TokenizeCreditCardInput!) { tokenizeCreditCard(input: $input)";

	public const string TokenizeCreditCardSelection =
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
}";

	public const string TokenizeMagstripeCard = "mutation TokenizeMagstripeCard($input: TokenizeMagstripeCardInput!) { tokenizeMagstripeCard(input: $input)";

	public const string TokenizeMagstripeCardSelection =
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
}";

	public const string TokenizeEmvCard = "mutation TokenizeEmvCard($input: TokenizeEmvCardInput!) { tokenizeEmvCard(input: $input)";

	public const string TokenizeEmvCardSelection =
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
}";

	public const string TokenizeCvv = "mutation TokenizeCvv($input: TokenizeCvvInput!) { tokenizeCvv(input: $input)";

	public const string TokenizeCvvSelection =
		@"clientMutationId
tokenizedCvv {
  id
}";

	public const string TokenizeNetworkToken = "mutation TokenizeNetworkToken($input: TokenizeNetworkTokenInput!) { tokenizeNetworkToken(input: $input)";

	public const string TokenizeNetworkTokenSelection =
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
}";

	public const string UpdateCreditCardBillingAddress = "mutation UpdateCreditCardBillingAddress($input: UpdateCreditCardBillingAddressInput!) { updateCreditCardBillingAddress(input: $input)";

	public const string UpdateCreditCardBillingAddressSelection =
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
verification {
  id
  legacyId
  paymentMethodSnapshot {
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
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  merchantAccountId
  status
  processorResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    additionalInformation
    mastercardTransactionLinkId
  }
  networkResponse {
    code
    message
  }
  createdAt
  gatewayRejectionReason
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  paymentMethodVerificationDetails {
    __typename
    ... on UsBankAccountVerificationDetails {
      method
      verificationDeterminedAt
    }
  }
}";

	public const string UpdateCreditCardCardholderName = "mutation UpdateCreditCardCardholderName($input: UpdateCreditCardCardholderNameInput!) { updateCreditCardCardholderName(input: $input)";

	public const string UpdateCreditCardCardholderNameSelection =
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
verification {
  id
  legacyId
  paymentMethodSnapshot {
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
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  merchantAccountId
  status
  processorResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    additionalInformation
    mastercardTransactionLinkId
  }
  networkResponse {
    code
    message
  }
  createdAt
  gatewayRejectionReason
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  paymentMethodVerificationDetails {
    __typename
    ... on UsBankAccountVerificationDetails {
      method
      verificationDeterminedAt
    }
  }
}";

	public const string UpdateCreditCardExpirationDate = "mutation UpdateCreditCardExpirationDate($input: UpdateCreditCardExpirationDateInput!) { updateCreditCardExpirationDate(input: $input)";

	public const string UpdateCreditCardExpirationDateSelection =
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
verification {
  id
  legacyId
  paymentMethodSnapshot {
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
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  merchantAccountId
  status
  processorResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    additionalInformation
    mastercardTransactionLinkId
  }
  networkResponse {
    code
    message
  }
  createdAt
  gatewayRejectionReason
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  paymentMethodVerificationDetails {
    __typename
    ... on UsBankAccountVerificationDetails {
      method
      verificationDeterminedAt
    }
  }
}";

	public const string Verifications = "query Verifications($input: VerificationSearchInput!, $first: Int, $after: String) { verifications(input: $input, first: $first, after: $after)";

	public const string VerificationsSelection =
		@"edges {
  cursor
  node {
    id
    legacyId
    paymentMethodSnapshot {
      __typename
      ... on CustomActionsPaymentMethodDetails {
        actionName
        fields {
          name
          displayValue
        }
      }
      ... on CreditCardDetails {
        brandCode
        last4
        bin
        binData {
          prepaid
          healthcare
          debit
          durbinRegulated
          commercial
          payroll
          issuingBank
          countryOfIssuance
          productId
          prepaidReloadable
          business
          consumer
          corporate
          purchase
        }
        expirationMonth
        expirationYear
        cardholderName
        uniqueNumberIdentifier
        origin {
          type
        }
        billingAddress {
          company
          addressLine1
          addressLine2
          fullName
          adminArea2
          adminArea1
          postalCode
          countryCode
        }
        cardOnFileNetworkTokenized
        paymentAccountReference
      }
      ... on PayPalTransactionDetails {
        authorizationId
        captureId
        customField
        payer {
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
        payee {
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
        payerStatus
        paymentId
        sellerProtectionStatus
        taxId
        taxIdType
        transactionFee {
          value
          currencyCode
        }
        description
        origin {
          type
        }
        appUsedForScanning
        recipientEmail
        recipientPhone {
          countryPhoneCode
          phoneNumber
          extensionNumber
        }
      }
      ... on VenmoAccountDetails {
        username
        venmoUserId
      }
      ... on UsBankAccountDetails {
        accountholderName
        accountType_as_UsBankAccountDetails: accountType
        ownershipType
        bankName
        last4
        routingNumber
        verified
        achMandate {
          acceptedAt
        }
      }
      ... on LocalPaymentDetails {
        origin {
          type
        }
        type
        displayName
        implicitlyVaultedPaymentMethodId
      }
      ... on CreditCardTransactionDetails {
        creditCard {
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
        networkTransactionId
        accountType_as_CreditCardTransactionDetails: accountType
        acquirerReferenceNumber
        processedWithCardOnFileNetworkToken
        accountBalance {
          value
          currencyCode
        }
        accountUpdaterDetails {
          status
        }
      }
      ... on SEPADirectDebitTransactionDetails {
        captureId
        transactionFee {
          value
          currencyCode
        }
        paymentId
      }
      ... on UsBankAccountTransactionDetails {
        usBankAccount {
          accountholderName
          accountType
          ownershipType
          bankName
          last4
          routingNumber
          verified
        }
        achType
        requestedAchType
      }
    }
    paymentMethod {
      id
      legacyId
      usage
      createdAt
    }
    merchantAccountId
    status
    processorResponse {
      legacyCode
      message
      cvvResponse
      avsPostalCodeResponse
      avsStreetAddressResponse
      additionalInformation
      mastercardTransactionLinkId
    }
    networkResponse {
      code
      message
    }
    createdAt
    gatewayRejectionReason
    riskData {
      id
      decision
      decisionReasons
      reasonDetails {
        code
        weight
        rank
      }
      deviceDataCaptured
      fraudServiceProvider
      liabilityShift {
        responsibleParty
        conditions
      }
      score
    }
    paymentMethodVerificationDetails {
      __typename
      ... on UsBankAccountVerificationDetails {
        method
        verificationDeterminedAt
      }
      ... on CreditCardVerificationDetails {
        amount {
          value
          currencyCode
        }
      }
    }
  }
}
pageInfo {
  hasNextPage
  hasPreviousPage
  startCursor
  endCursor
}";
}
