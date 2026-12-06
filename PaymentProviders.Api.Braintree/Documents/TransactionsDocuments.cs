namespace PaymentProviders.Api.Braintree.Documents;

internal static class TransactionsDocuments
{
	public const string AuthorizePaymentMethod = "mutation AuthorizePaymentMethod($input: AuthorizePaymentMethodInput!) { authorizePaymentMethod(input: $input)";

	public const string AuthorizePaymentMethodSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string AuthorizeCreditCard = "mutation AuthorizeCreditCard($input: AuthorizeCreditCardInput!) { authorizeCreditCard(input: $input)";

	public const string AuthorizeCreditCardSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string AuthorizeInStoreCreditCard = "mutation AuthorizeInStoreCreditCard($input: AuthorizeInStoreCreditCardInput!) { authorizeInStoreCreditCard(input: $input)";

	public const string AuthorizeInStoreCreditCardSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string ChargePaymentMethod = "mutation ChargePaymentMethod($input: ChargePaymentMethodInput!) { chargePaymentMethod(input: $input)";

	public const string ChargePaymentMethodSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string ChargeCreditCard = "mutation ChargeCreditCard($input: ChargeCreditCardInput!) { chargeCreditCard(input: $input)";

	public const string ChargeCreditCardSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string ChargeInStoreCreditCard = "mutation ChargeInStoreCreditCard($input: ChargeInStoreCreditCardInput!) { chargeInStoreCreditCard(input: $input)";

	public const string ChargeInStoreCreditCardSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string CaptureTransaction = "mutation CaptureTransaction($input: CaptureTransactionInput!) { captureTransaction(input: $input)";

	public const string CaptureTransactionSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string PartialCaptureTransaction = "mutation PartialCaptureTransaction($input: PartialCaptureTransactionInput!) { partialCaptureTransaction(input: $input)";

	public const string PartialCaptureTransactionSelection =
		@"clientMutationId
capture {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string UpdateEmvCaptureData = "mutation UpdateEmvCaptureData($input: UpdateEmvCaptureDataInput!) { updateEmvCaptureData(input: $input)";

	public const string UpdateEmvCaptureDataSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string UpdateTransactionAmount = "mutation UpdateTransactionAmount($input: UpdateTransactionAmountInput!) { updateTransactionAmount(input: $input)";

	public const string UpdateTransactionAmountSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string UpdateCustomFields = "mutation UpdateCustomFields($input: UpdateCustomFieldsInput!) { updateCustomFields(input: $input)";

	public const string UpdateCustomFieldsSelection =
		@"clientMutationId
customFields {
  name
  value
}";

	public const string VoidTransaction = "mutation VoidTransaction($input: VoidTransactionInput!) { voidTransaction(input: $input)";

	public const string VoidTransactionSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string ReverseTransaction = "mutation ReverseTransaction($input: ReverseTransactionInput!) { reverseTransaction(input: $input)";

	public const string ReverseTransactionSelection =
		@"clientMutationId
reversal {
  __typename
  ... on Refund {
    id
    legacyId
    createdAt
    amount {
      value
      currencyCode
    }
    orderId
    status
    processorAuthorizationResponse {
      legacyCode
      message
      cvvResponse
      avsPostalCodeResponse
      avsStreetAddressResponse
      authorizationId
      additionalInformation
      retrievalReferenceNumber
      emvData
      mastercardTransactionLinkId
    }
    statusHistory {
      __typename
      ... on AuthorizationExpiredEvent {
        status
        timestamp
        source
        terminal
      }
      ... on AuthorizedEvent {
        status
        timestamp
        source
        riskDecision
        terminal
        authorizationExpiresAt
        userName
      }
      ... on FailedEvent {
        status
        timestamp
        source
        riskDecision
        terminal
        userName
      }
      ... on GatewayRejectedEvent {
        status
        timestamp
        source
        gatewayRejectionReason
        riskDecision
        terminal
        userName
      }
      ... on ProcessorDeclinedEvent {
        status
        timestamp
        source
        declineType
        riskDecision
        terminal
        userName
      }
      ... on SettledEvent {
        status
        timestamp
        source
        terminal
        settlementBatchId
      }
      ... on SettlementConfirmedEvent {
        status
        timestamp
        source
        terminal
      }
      ... on SettlementDeclinedEvent {
        status
        timestamp
        source
        terminal
      }
      ... on SettlementPendingEvent {
        status
        timestamp
        source
        terminal
        userName
      }
      ... on SettlingEvent {
        status
        timestamp
        source
        terminal
      }
      ... on SubmittedForSettlementEvent {
        status
        timestamp
        source
        terminal
        userName
      }
      ... on VoidedEvent {
        status
        timestamp
        source
        terminal
        userName
      }
    }
    details {
      __typename
      ... on PayPalRefundDetails {
        refundId_as_PayPalRefundDetails: refundId
        description
        reason
      }
      ... on PayPalLocalPaymentRefundDetails {
        refundId_as_PayPalLocalPaymentRefundDetails: refundId
      }
      ... on SEPADirectDebitRefundDetails {
        refundId_as_SEPADirectDebitRefundDetails: refundId
        paymentId
      }
    }
    merchantAccountId
    source
    refundedTransaction {
      id
      legacyId
      createdAt
      merchantId
      merchantAccountId
      merchantName
      orderId
      purchaseOrderNumber
      status
      channel
      source
      scaExemptionRequested
      discountAmount
      surchargeAmount
      retried
      upcomingRetryDate
      paymentInitiatedAt
      processingMode
      partiallyAuthorized
    }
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
    surchargeAmount
    lineItems {
      name
      kind
      quantity
      unitAmount
      totalAmount
      unitTaxAmount
      taxAmount
      discountAmount
      unitOfMeasure
      productCode
      commodityCode
      description
      url
      itemType
      imageUrl
    }
    customFields {
      name
      value
    }
    descriptor {
      name
      phone
      url
    }
    disbursementDetails {
      date
      exchangeRate
      fundsHeld
    }
    paymentInitiatedAt
    merchantId
  }
  ... on Transaction {
    id
    legacyId
    createdAt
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
    amount {
      value
      currencyCode
    }
    initialRequestedAuthorizationAmount {
      value
      currencyCode
    }
    customFields {
      name
      value
    }
    merchantId
    merchantAccountId
    merchantName
    merchantAddress {
      company
      addressLine1
      addressLine2
      fullName
      adminArea2
      adminArea1
      postalCode
      countryCode
    }
    orderId
    purchaseOrderNumber
    status
    processorAuthorizationResponse {
      legacyCode
      message
      cvvResponse
      avsPostalCodeResponse
      avsStreetAddressResponse
      authorizationId
      additionalInformation
      retrievalReferenceNumber
      emvData
      mastercardTransactionLinkId
    }
    processorSettlementResponse {
      legacyCode
      message
      achReturnCode
      achRejectReason
    }
    riskData {
      id
      decision
      decisionReasons
      deviceDataCaptured
      fraudServiceProvider
      score
    }
    descriptor {
      name
      phone
      url
    }
    statusHistory {
      __typename
      ... on AuthorizationExpiredEvent {
        status
        timestamp
        source
        terminal
      }
      ... on AuthorizedEvent {
        status
        timestamp
        source
        riskDecision
        terminal
        authorizationExpiresAt
        userName
      }
      ... on FailedEvent {
        status
        timestamp
        source
        riskDecision
        terminal
        userName
      }
      ... on GatewayRejectedEvent {
        status
        timestamp
        source
        gatewayRejectionReason
        riskDecision
        terminal
        userName
      }
      ... on ProcessorDeclinedEvent {
        status
        timestamp
        source
        declineType
        riskDecision
        terminal
        userName
      }
      ... on SettledEvent {
        status
        timestamp
        source
        terminal
        settlementBatchId
      }
      ... on SettlementConfirmedEvent {
        status
        timestamp
        source
        terminal
      }
      ... on SettlementDeclinedEvent {
        status
        timestamp
        source
        terminal
      }
      ... on SettlementPendingEvent {
        status
        timestamp
        source
        terminal
        userName
      }
      ... on SettlingEvent {
        status
        timestamp
        source
        terminal
      }
      ... on SubmittedForSettlementEvent {
        status
        timestamp
        source
        terminal
        userName
      }
      ... on VoidedEvent {
        status
        timestamp
        source
        terminal
        userName
      }
    }
    channel
    source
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
    shipping {
      shippingAmount
      shipsFromPostalCode
      shippingMethod
      shippingTaxAmount
    }
    tax {
      taxAmount
      taxExempt
    }
    scaExemptionRequested
    discountAmount
    surchargeAmount
    lineItems {
      name
      kind
      quantity
      unitAmount
      totalAmount
      unitTaxAmount
      taxAmount
      discountAmount
      unitOfMeasure
      productCode
      commodityCode
      description
      url
      itemType
      imageUrl
    }
    refunds {
      id
      legacyId
      createdAt
      orderId
      status
      merchantAccountId
      source
      surchargeAmount
      paymentInitiatedAt
      merchantId
    }
    partialCaptureDetails {
      __typename
    }
    disputes {
      id
      legacyId
      caseNumber
      createdAt
      receivedDate
      referenceNumber
      responseDeadline
      replyByDate
      type
      status
      protectionLevel
      preDisputeProgram
      remainingFileEvidenceStorage
    }
    disbursementDetails {
      date
      exchangeRate
      fundsHeld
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
    authorizationAdjustments {
      successful
      timestamp
    }
    retried
    upcomingRetryDate
    installmentDetails {
      count
    }
    paymentInitiatedAt
    processingMode
    partiallyAuthorized
  }
}";

	public const string ReverseEmvTransaction = "mutation ReverseEmvTransaction($input: ReverseEmvTransactionInput!) { reverseEmvTransaction(input: $input)";

	public const string ReverseEmvTransactionSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string ReverseRefund = "mutation ReverseRefund($input: ReverseRefundInput!) { reverseRefund(input: $input)";

	public const string ReverseRefundSelection =
		@"clientMutationId
refund {
  id
  legacyId
  createdAt
  amount {
    value
    currencyCode
  }
  orderId
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  details {
    __typename
    ... on PayPalRefundDetails {
      refundId_as_PayPalRefundDetails: refundId
      description
      reason
    }
    ... on PayPalLocalPaymentRefundDetails {
      refundId_as_PayPalLocalPaymentRefundDetails: refundId
    }
    ... on SEPADirectDebitRefundDetails {
      refundId_as_SEPADirectDebitRefundDetails: refundId
      paymentId
    }
  }
  merchantAccountId
  source
  refundedTransaction {
    id
    legacyId
    createdAt
    merchantId
    merchantAccountId
    merchantName
    orderId
    purchaseOrderNumber
    status
    channel
    source
    scaExemptionRequested
    discountAmount
    surchargeAmount
    retried
    upcomingRetryDate
    paymentInitiatedAt
    processingMode
    partiallyAuthorized
  }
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
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  customFields {
    name
    value
  }
  descriptor {
    name
    phone
    url
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
  }
  paymentInitiatedAt
  merchantId
}";

	public const string RefundTransaction = "mutation RefundTransaction($input: RefundTransactionInput!) { refundTransaction(input: $input)";

	public const string RefundTransactionSelection =
		@"clientMutationId
refund {
  id
  legacyId
  createdAt
  amount {
    value
    currencyCode
  }
  orderId
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  details {
    __typename
    ... on PayPalRefundDetails {
      refundId_as_PayPalRefundDetails: refundId
      description
      reason
    }
    ... on PayPalLocalPaymentRefundDetails {
      refundId_as_PayPalLocalPaymentRefundDetails: refundId
    }
    ... on SEPADirectDebitRefundDetails {
      refundId_as_SEPADirectDebitRefundDetails: refundId
      paymentId
    }
  }
  merchantAccountId
  source
  refundedTransaction {
    id
    legacyId
    createdAt
    merchantId
    merchantAccountId
    merchantName
    orderId
    purchaseOrderNumber
    status
    channel
    source
    scaExemptionRequested
    discountAmount
    surchargeAmount
    retried
    upcomingRetryDate
    paymentInitiatedAt
    processingMode
    partiallyAuthorized
  }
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
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  customFields {
    name
    value
  }
  descriptor {
    name
    phone
    url
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
  }
  paymentInitiatedAt
  merchantId
}";

	public const string RefundCreditCard = "mutation RefundCreditCard($input: RefundCreditCardInput!) { refundCreditCard(input: $input)";

	public const string RefundCreditCardSelection =
		@"clientMutationId
refund {
  id
  legacyId
  createdAt
  amount {
    value
    currencyCode
  }
  orderId
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  details {
    __typename
    ... on PayPalRefundDetails {
      refundId_as_PayPalRefundDetails: refundId
      description
      reason
    }
    ... on PayPalLocalPaymentRefundDetails {
      refundId_as_PayPalLocalPaymentRefundDetails: refundId
    }
    ... on SEPADirectDebitRefundDetails {
      refundId_as_SEPADirectDebitRefundDetails: refundId
      paymentId
    }
  }
  merchantAccountId
  source
  refundedTransaction {
    id
    legacyId
    createdAt
    merchantId
    merchantAccountId
    merchantName
    orderId
    purchaseOrderNumber
    status
    channel
    source
    scaExemptionRequested
    discountAmount
    surchargeAmount
    retried
    upcomingRetryDate
    paymentInitiatedAt
    processingMode
    partiallyAuthorized
  }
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
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  customFields {
    name
    value
  }
  descriptor {
    name
    phone
    url
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
  }
  paymentInitiatedAt
  merchantId
}";

	public const string RefundInStoreCreditCard = "mutation RefundInStoreCreditCard($input: RefundInStoreCreditCardInput!) { refundInStoreCreditCard(input: $input)";

	public const string RefundInStoreCreditCardSelection =
		@"clientMutationId
refund {
  id
  legacyId
  createdAt
  amount {
    value
    currencyCode
  }
  orderId
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  details {
    __typename
    ... on PayPalRefundDetails {
      refundId_as_PayPalRefundDetails: refundId
      description
      reason
    }
    ... on PayPalLocalPaymentRefundDetails {
      refundId_as_PayPalLocalPaymentRefundDetails: refundId
    }
    ... on SEPADirectDebitRefundDetails {
      refundId_as_SEPADirectDebitRefundDetails: refundId
      paymentId
    }
  }
  merchantAccountId
  source
  refundedTransaction {
    id
    legacyId
    createdAt
    merchantId
    merchantAccountId
    merchantName
    orderId
    purchaseOrderNumber
    status
    channel
    source
    scaExemptionRequested
    discountAmount
    surchargeAmount
    retried
    upcomingRetryDate
    paymentInitiatedAt
    processingMode
    partiallyAuthorized
  }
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
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  customFields {
    name
    value
  }
  descriptor {
    name
    phone
    url
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
  }
  paymentInitiatedAt
  merchantId
}";

	public const string CreateOfflineDeclinedTransaction = "mutation CreateOfflineDeclinedTransaction($input: CreateOfflineDeclinedTransactionInput!) { createOfflineDeclinedTransaction(input: $input)";

	public const string CreateOfflineDeclinedTransactionSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string CreateTransactionPackageTracking = "mutation CreateTransactionPackageTracking($input: CreateTransactionPackageTrackingInput!) { createTransactionPackageTracking(input: $input)";

	public const string CreateTransactionPackageTrackingSelection =
		@"clientMutationId
packageTracker {
  id
  trackingNumber
  carrier
  paypalTrackerId
}
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string SandboxSettleTransaction = "mutation SandboxSettleTransaction($input: SandboxSettleTransactionInput!) { sandboxSettleTransaction(input: $input)";

	public const string SandboxSettleTransactionSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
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
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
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
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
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
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string PerformThreeDSecureLookup = "mutation PerformThreeDSecureLookup($input: PerformThreeDSecureLookupInput!) { performThreeDSecureLookup(input: $input)";

	public const string PerformThreeDSecureLookupSelection =
		@"clientMutationId
threeDSecureLookupData {
  acsUrl
  authenticationId
  version
  pareq
  md
  termUrl
  transactionId
}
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

	public const string CreateTransactionRiskContext = "mutation CreateTransactionRiskContext($input: CreateTransactionRiskContextInput!) { createTransactionRiskContext(input: $input)";

	public const string CreateTransactionRiskContextSelection =
		@"clientMutationId
paypalRiskCorrelationId";

	public const string EvaluateTransactionRisk = "mutation EvaluateTransactionRisk($input: EvaluateTransactionRiskInput!) { evaluateTransactionRisk(input: $input)";

	public const string EvaluateTransactionRiskSelection =
		@"clientMutationId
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
}";

	public const string SubmitTransactionFeedback = "mutation SubmitTransactionFeedback($input: SubmitTransactionFeedbackInput!) { submitTransactionFeedback(input: $input)";

	public const string SubmitTransactionFeedbackSelection =
		@"clientMutationId";

	public const string Transactions = "query Transactions($input: TransactionSearchInput!, $first: Int, $after: String) { transactions(input: $input, first: $first, after: $after)";

	public const string TransactionsSelection =
		@"edges {
  cursor
  node {
    id
    legacyId
    createdAt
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
    amount {
      value
      currencyCode
    }
    initialRequestedAuthorizationAmount {
      value
      currencyCode
    }
    customFields {
      name
      value
    }
    merchantId
    merchantAccountId
    merchantName
    merchantAddress {
      company
      addressLine1
      addressLine2
      fullName
      adminArea2
      adminArea1
      postalCode
      countryCode
      phone {
        countryPhoneCode
        phoneNumber
        extensionNumber
      }
    }
    orderId
    purchaseOrderNumber
    status
    processorAuthorizationResponse {
      legacyCode
      message
      cvvResponse
      avsPostalCodeResponse
      avsStreetAddressResponse
      authorizationId
      additionalInformation
      retrievalReferenceNumber
      emvData
      mastercardTransactionLinkId
    }
    processorSettlementResponse {
      legacyCode
      message
      achReturnCode
      achRejectReason
    }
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
    descriptor {
      name
      phone
      url
    }
    statusHistory {
      __typename
      ... on AuthorizationExpiredEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        terminal
      }
      ... on AuthorizedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_AuthorizedEvent: processorResponse {
          legacyCode
          message
          cvvResponse
          avsPostalCodeResponse
          avsStreetAddressResponse
          authorizationId
          additionalInformation
          retrievalReferenceNumber
          emvData
          mastercardTransactionLinkId
        }
        networkResponse {
          code
          message
        }
        riskDecision
        terminal
        authorizationExpiresAt
        userName
      }
      ... on FailedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_FailedEvent: processorResponse {
          legacyCode
          message
          cvvResponse
          avsPostalCodeResponse
          avsStreetAddressResponse
          authorizationId
          additionalInformation
          retrievalReferenceNumber
          emvData
          mastercardTransactionLinkId
        }
        networkResponse {
          code
          message
        }
        merchantAdviceCodeResponse {
          code
          message
        }
        riskDecision
        terminal
        userName
      }
      ... on GatewayRejectedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        gatewayRejectionReason
        processorResponse_as_GatewayRejectedEvent: processorResponse {
          legacyCode
          message
          cvvResponse
          avsPostalCodeResponse
          avsStreetAddressResponse
          authorizationId
          additionalInformation
          retrievalReferenceNumber
          emvData
          mastercardTransactionLinkId
        }
        networkResponse {
          code
          message
        }
        merchantAdviceCodeResponse {
          code
          message
        }
        riskDecision
        terminal
        userName
      }
      ... on ProcessorDeclinedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        declineType
        processorResponse_as_ProcessorDeclinedEvent: processorResponse {
          legacyCode
          message
          cvvResponse
          avsPostalCodeResponse
          avsStreetAddressResponse
          authorizationId
          additionalInformation
          retrievalReferenceNumber
          emvData
          mastercardTransactionLinkId
        }
        networkResponse {
          code
          message
        }
        merchantAdviceCodeResponse {
          code
          message
        }
        riskDecision
        terminal
        userName
      }
      ... on SettledEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_SettledEvent: processorResponse {
          legacyCode
          message
          achReturnCode
          achRejectReason
        }
        terminal
        settlementBatchId
      }
      ... on SettlementConfirmedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_SettlementConfirmedEvent: processorResponse {
          legacyCode
          message
          achReturnCode
          achRejectReason
        }
        terminal
      }
      ... on SettlementDeclinedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_SettlementDeclinedEvent: processorResponse {
          legacyCode
          message
          achReturnCode
          achRejectReason
        }
        terminal
      }
      ... on SettlementPendingEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_SettlementPendingEvent: processorResponse {
          legacyCode
          message
          achReturnCode
          achRejectReason
        }
        terminal
        userName
      }
      ... on SettlingEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        terminal
      }
      ... on SubmittedForSettlementEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        terminal
        userName
      }
      ... on VoidedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        terminal
        userName
      }
    }
    channel
    source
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
    shipping {
      shippingAddress {
        company
        addressLine1
        addressLine2
        fullName
        adminArea2
        adminArea1
        postalCode
        countryCode
      }
      shippingAmount
      shipsFromPostalCode
      shippingMethod
      packageTrackers {
        id
        trackingNumber
        carrier
        paypalTrackerId
      }
      shippingTaxAmount
    }
    tax {
      taxAmount
      taxExempt
    }
    scaExemptionRequested
    discountAmount
    surchargeAmount
    lineItems {
      name
      kind
      quantity
      unitAmount
      totalAmount
      unitTaxAmount
      taxAmount
      discountAmount
      unitOfMeasure
      productCode
      commodityCode
      description
      url
      itemType
      imageUrl
      upc {
        upcCode
        upcType
      }
    }
    refunds {
      id
      legacyId
      createdAt
      orderId
      status
      merchantAccountId
      source
      surchargeAmount
      paymentInitiatedAt
      merchantId
    }
    partialCaptureDetails {
      __typename
      ... on ParentAuthorization {
        totalAmountAuthorized {
          value
          currencyCode
        }
      }
    }
    disputes {
      id
      legacyId
      caseNumber
      createdAt
      receivedDate
      referenceNumber
      responseDeadline
      replyByDate
      type
      status
      protectionLevel
      preDisputeProgram
      remainingFileEvidenceStorage
    }
    facilitatorDetails {
      oauthApplication {
        clientId
        name
      }
    }
    disbursementDetails {
      date
      amount {
        value
        currencyCode
      }
      exchangeRate
      fundsHeld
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
      phone {
        countryPhoneCode
        phoneNumber
        extensionNumber
      }
    }
    authorizationAdjustments {
      amount {
        value
        currencyCode
      }
      successful
      timestamp
      processorResponse {
        legacyCode
        message
        declineType
      }
    }
    retried
    upcomingRetryDate
    installmentDetails {
      count
      installments {
        id
        projectedDisbursementDate
        actualDisbursementDate
        amount
      }
    }
    paymentInitiatedAt
    processingMode
    partiallyAuthorized
  }
}
pageInfo {
  hasNextPage
  hasPreviousPage
  startCursor
  endCursor
}";

	public const string Refunds = "query Refunds($input: RefundSearchInput!, $first: Int, $after: String) { refunds(input: $input, first: $first, after: $after)";

	public const string RefundsSelection =
		@"edges {
  cursor
  node {
    id
    legacyId
    createdAt
    amount {
      value
      currencyCode
    }
    orderId
    status
    processorAuthorizationResponse {
      legacyCode
      message
      cvvResponse
      avsPostalCodeResponse
      avsStreetAddressResponse
      authorizationId
      additionalInformation
      retrievalReferenceNumber
      emvData
      mastercardTransactionLinkId
    }
    statusHistory {
      __typename
      ... on AuthorizationExpiredEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        terminal
      }
      ... on AuthorizedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_AuthorizedEvent: processorResponse {
          legacyCode
          message
          cvvResponse
          avsPostalCodeResponse
          avsStreetAddressResponse
          authorizationId
          additionalInformation
          retrievalReferenceNumber
          emvData
          mastercardTransactionLinkId
        }
        networkResponse {
          code
          message
        }
        riskDecision
        terminal
        authorizationExpiresAt
        userName
      }
      ... on FailedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_FailedEvent: processorResponse {
          legacyCode
          message
          cvvResponse
          avsPostalCodeResponse
          avsStreetAddressResponse
          authorizationId
          additionalInformation
          retrievalReferenceNumber
          emvData
          mastercardTransactionLinkId
        }
        networkResponse {
          code
          message
        }
        merchantAdviceCodeResponse {
          code
          message
        }
        riskDecision
        terminal
        userName
      }
      ... on GatewayRejectedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        gatewayRejectionReason
        processorResponse_as_GatewayRejectedEvent: processorResponse {
          legacyCode
          message
          cvvResponse
          avsPostalCodeResponse
          avsStreetAddressResponse
          authorizationId
          additionalInformation
          retrievalReferenceNumber
          emvData
          mastercardTransactionLinkId
        }
        networkResponse {
          code
          message
        }
        merchantAdviceCodeResponse {
          code
          message
        }
        riskDecision
        terminal
        duplicateOf {
          id
          legacyId
          createdAt
          merchantId
          merchantAccountId
          merchantName
          orderId
          purchaseOrderNumber
          status
          channel
          source
          scaExemptionRequested
          discountAmount
          surchargeAmount
          retried
          upcomingRetryDate
          paymentInitiatedAt
          processingMode
          partiallyAuthorized
        }
        userName
      }
      ... on ProcessorDeclinedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        declineType
        processorResponse_as_ProcessorDeclinedEvent: processorResponse {
          legacyCode
          message
          cvvResponse
          avsPostalCodeResponse
          avsStreetAddressResponse
          authorizationId
          additionalInformation
          retrievalReferenceNumber
          emvData
          mastercardTransactionLinkId
        }
        networkResponse {
          code
          message
        }
        merchantAdviceCodeResponse {
          code
          message
        }
        riskDecision
        terminal
        userName
      }
      ... on SettledEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_SettledEvent: processorResponse {
          legacyCode
          message
          achReturnCode
          achRejectReason
        }
        terminal
        settlementBatchId
      }
      ... on SettlementConfirmedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_SettlementConfirmedEvent: processorResponse {
          legacyCode
          message
          achReturnCode
          achRejectReason
        }
        terminal
      }
      ... on SettlementDeclinedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_SettlementDeclinedEvent: processorResponse {
          legacyCode
          message
          achReturnCode
          achRejectReason
        }
        terminal
      }
      ... on SettlementPendingEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        processorResponse_as_SettlementPendingEvent: processorResponse {
          legacyCode
          message
          achReturnCode
          achRejectReason
        }
        terminal
        userName
      }
      ... on SettlingEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        terminal
      }
      ... on SubmittedForSettlementEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        terminal
        userName
      }
      ... on VoidedEvent {
        status
        timestamp
        amount {
          value
          currencyCode
        }
        source
        terminal
        userName
      }
    }
    details {
      __typename
      ... on PayPalRefundDetails {
        refundId_as_PayPalRefundDetails: refundId
        refundedFee {
          value
          currencyCode
        }
        description
        reason
      }
      ... on PayPalLocalPaymentRefundDetails {
        refundId_as_PayPalLocalPaymentRefundDetails: refundId
        refundedFee {
          value
          currencyCode
        }
      }
      ... on SEPADirectDebitRefundDetails {
        refundId_as_SEPADirectDebitRefundDetails: refundId
        refundedFee {
          value
          currencyCode
        }
        paymentId
      }
    }
    merchantAccountId
    source
    refundedTransaction {
      id
      legacyId
      createdAt
      merchantId
      merchantAccountId
      merchantName
      orderId
      purchaseOrderNumber
      status
      channel
      source
      scaExemptionRequested
      discountAmount
      surchargeAmount
      retried
      upcomingRetryDate
      paymentInitiatedAt
      processingMode
      partiallyAuthorized
    }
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
    surchargeAmount
    lineItems {
      name
      kind
      quantity
      unitAmount
      totalAmount
      unitTaxAmount
      taxAmount
      discountAmount
      unitOfMeasure
      productCode
      commodityCode
      description
      url
      itemType
      imageUrl
      upc {
        upcCode
        upcType
      }
    }
    customFields {
      name
      value
    }
    descriptor {
      name
      phone
      url
    }
    disbursementDetails {
      date
      amount {
        value
        currencyCode
      }
      exchangeRate
      fundsHeld
    }
    paymentInitiatedAt
    merchantId
  }
}
pageInfo {
  hasNextPage
  hasPreviousPage
  startCursor
  endCursor
}";

	public const string Payments = "query Payments($input: PaymentSearchInput!, $first: Int, $after: String) { payments(input: $input, first: $first, after: $after)";

	public const string PaymentsSelection =
		@"edges {
  cursor
  node {
    __typename
    ... on Refund {
      id
      legacyId
      createdAt
      amount {
        value
        currencyCode
      }
      orderId
      status
      processorAuthorizationResponse {
        legacyCode
        message
        cvvResponse
        avsPostalCodeResponse
        avsStreetAddressResponse
        authorizationId
        additionalInformation
        retrievalReferenceNumber
        emvData
        mastercardTransactionLinkId
      }
      statusHistory {
        __typename
        ... on AuthorizationExpiredEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          terminal
        }
        ... on AuthorizedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_AuthorizedEvent: processorResponse {
            legacyCode
            message
            cvvResponse
            avsPostalCodeResponse
            avsStreetAddressResponse
            authorizationId
            additionalInformation
            retrievalReferenceNumber
            emvData
            mastercardTransactionLinkId
          }
          networkResponse {
            code
            message
          }
          riskDecision
          terminal
          authorizationExpiresAt
          userName
        }
        ... on FailedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_FailedEvent: processorResponse {
            legacyCode
            message
            cvvResponse
            avsPostalCodeResponse
            avsStreetAddressResponse
            authorizationId
            additionalInformation
            retrievalReferenceNumber
            emvData
            mastercardTransactionLinkId
          }
          networkResponse {
            code
            message
          }
          merchantAdviceCodeResponse {
            code
            message
          }
          riskDecision
          terminal
          userName
        }
        ... on GatewayRejectedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          gatewayRejectionReason
          processorResponse_as_GatewayRejectedEvent: processorResponse {
            legacyCode
            message
            cvvResponse
            avsPostalCodeResponse
            avsStreetAddressResponse
            authorizationId
            additionalInformation
            retrievalReferenceNumber
            emvData
            mastercardTransactionLinkId
          }
          networkResponse {
            code
            message
          }
          merchantAdviceCodeResponse {
            code
            message
          }
          riskDecision
          terminal
          duplicateOf {
            id
            legacyId
            createdAt
            merchantId
            merchantAccountId
            merchantName
            orderId
            purchaseOrderNumber
            status
            channel
            source
            scaExemptionRequested
            discountAmount
            surchargeAmount
            retried
            upcomingRetryDate
            paymentInitiatedAt
            processingMode
            partiallyAuthorized
          }
          userName
        }
        ... on ProcessorDeclinedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          declineType
          processorResponse_as_ProcessorDeclinedEvent: processorResponse {
            legacyCode
            message
            cvvResponse
            avsPostalCodeResponse
            avsStreetAddressResponse
            authorizationId
            additionalInformation
            retrievalReferenceNumber
            emvData
            mastercardTransactionLinkId
          }
          networkResponse {
            code
            message
          }
          merchantAdviceCodeResponse {
            code
            message
          }
          riskDecision
          terminal
          userName
        }
        ... on SettledEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_SettledEvent: processorResponse {
            legacyCode
            message
            achReturnCode
            achRejectReason
          }
          terminal
          settlementBatchId
        }
        ... on SettlementConfirmedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_SettlementConfirmedEvent: processorResponse {
            legacyCode
            message
            achReturnCode
            achRejectReason
          }
          terminal
        }
        ... on SettlementDeclinedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_SettlementDeclinedEvent: processorResponse {
            legacyCode
            message
            achReturnCode
            achRejectReason
          }
          terminal
        }
        ... on SettlementPendingEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_SettlementPendingEvent: processorResponse {
            legacyCode
            message
            achReturnCode
            achRejectReason
          }
          terminal
          userName
        }
        ... on SettlingEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          terminal
        }
        ... on SubmittedForSettlementEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          terminal
          userName
        }
        ... on VoidedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          terminal
          userName
        }
      }
      details {
        __typename
        ... on PayPalRefundDetails {
          refundId_as_PayPalRefundDetails: refundId
          refundedFee {
            value
            currencyCode
          }
          description
          reason
        }
        ... on PayPalLocalPaymentRefundDetails {
          refundId_as_PayPalLocalPaymentRefundDetails: refundId
          refundedFee {
            value
            currencyCode
          }
        }
        ... on SEPADirectDebitRefundDetails {
          refundId_as_SEPADirectDebitRefundDetails: refundId
          refundedFee {
            value
            currencyCode
          }
          paymentId
        }
      }
      merchantAccountId
      source
      refundedTransaction {
        id
        legacyId
        createdAt
        merchantId
        merchantAccountId
        merchantName
        orderId
        purchaseOrderNumber
        status
        channel
        source
        scaExemptionRequested
        discountAmount
        surchargeAmount
        retried
        upcomingRetryDate
        paymentInitiatedAt
        processingMode
        partiallyAuthorized
      }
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
      surchargeAmount
      lineItems {
        name
        kind
        quantity
        unitAmount
        totalAmount
        unitTaxAmount
        taxAmount
        discountAmount
        unitOfMeasure
        productCode
        commodityCode
        description
        url
        itemType
        imageUrl
        upc {
          upcCode
          upcType
        }
      }
      customFields {
        name
        value
      }
      descriptor {
        name
        phone
        url
      }
      disbursementDetails {
        date
        amount {
          value
          currencyCode
        }
        exchangeRate
        fundsHeld
      }
      paymentInitiatedAt
      merchantId
    }
    ... on Transaction {
      id
      legacyId
      createdAt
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
      amount {
        value
        currencyCode
      }
      initialRequestedAuthorizationAmount {
        value
        currencyCode
      }
      customFields {
        name
        value
      }
      merchantId
      merchantAccountId
      merchantName
      merchantAddress {
        company
        addressLine1
        addressLine2
        fullName
        adminArea2
        adminArea1
        postalCode
        countryCode
        phone {
          countryPhoneCode
          phoneNumber
          extensionNumber
        }
      }
      orderId
      purchaseOrderNumber
      status
      processorAuthorizationResponse {
        legacyCode
        message
        cvvResponse
        avsPostalCodeResponse
        avsStreetAddressResponse
        authorizationId
        additionalInformation
        retrievalReferenceNumber
        emvData
        mastercardTransactionLinkId
      }
      processorSettlementResponse {
        legacyCode
        message
        achReturnCode
        achRejectReason
      }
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
      descriptor {
        name
        phone
        url
      }
      statusHistory {
        __typename
        ... on AuthorizationExpiredEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          terminal
        }
        ... on AuthorizedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_AuthorizedEvent: processorResponse {
            legacyCode
            message
            cvvResponse
            avsPostalCodeResponse
            avsStreetAddressResponse
            authorizationId
            additionalInformation
            retrievalReferenceNumber
            emvData
            mastercardTransactionLinkId
          }
          networkResponse {
            code
            message
          }
          riskDecision
          terminal
          authorizationExpiresAt
          userName
        }
        ... on FailedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_FailedEvent: processorResponse {
            legacyCode
            message
            cvvResponse
            avsPostalCodeResponse
            avsStreetAddressResponse
            authorizationId
            additionalInformation
            retrievalReferenceNumber
            emvData
            mastercardTransactionLinkId
          }
          networkResponse {
            code
            message
          }
          merchantAdviceCodeResponse {
            code
            message
          }
          riskDecision
          terminal
          userName
        }
        ... on GatewayRejectedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          gatewayRejectionReason
          processorResponse_as_GatewayRejectedEvent: processorResponse {
            legacyCode
            message
            cvvResponse
            avsPostalCodeResponse
            avsStreetAddressResponse
            authorizationId
            additionalInformation
            retrievalReferenceNumber
            emvData
            mastercardTransactionLinkId
          }
          networkResponse {
            code
            message
          }
          merchantAdviceCodeResponse {
            code
            message
          }
          riskDecision
          terminal
          userName
        }
        ... on ProcessorDeclinedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          declineType
          processorResponse_as_ProcessorDeclinedEvent: processorResponse {
            legacyCode
            message
            cvvResponse
            avsPostalCodeResponse
            avsStreetAddressResponse
            authorizationId
            additionalInformation
            retrievalReferenceNumber
            emvData
            mastercardTransactionLinkId
          }
          networkResponse {
            code
            message
          }
          merchantAdviceCodeResponse {
            code
            message
          }
          riskDecision
          terminal
          userName
        }
        ... on SettledEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_SettledEvent: processorResponse {
            legacyCode
            message
            achReturnCode
            achRejectReason
          }
          terminal
          settlementBatchId
        }
        ... on SettlementConfirmedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_SettlementConfirmedEvent: processorResponse {
            legacyCode
            message
            achReturnCode
            achRejectReason
          }
          terminal
        }
        ... on SettlementDeclinedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_SettlementDeclinedEvent: processorResponse {
            legacyCode
            message
            achReturnCode
            achRejectReason
          }
          terminal
        }
        ... on SettlementPendingEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          processorResponse_as_SettlementPendingEvent: processorResponse {
            legacyCode
            message
            achReturnCode
            achRejectReason
          }
          terminal
          userName
        }
        ... on SettlingEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          terminal
        }
        ... on SubmittedForSettlementEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          terminal
          userName
        }
        ... on VoidedEvent {
          status
          timestamp
          amount {
            value
            currencyCode
          }
          source
          terminal
          userName
        }
      }
      channel
      source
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
      shipping {
        shippingAddress {
          company
          addressLine1
          addressLine2
          fullName
          adminArea2
          adminArea1
          postalCode
          countryCode
        }
        shippingAmount
        shipsFromPostalCode
        shippingMethod
        packageTrackers {
          id
          trackingNumber
          carrier
          paypalTrackerId
        }
        shippingTaxAmount
      }
      tax {
        taxAmount
        taxExempt
      }
      scaExemptionRequested
      discountAmount
      surchargeAmount
      lineItems {
        name
        kind
        quantity
        unitAmount
        totalAmount
        unitTaxAmount
        taxAmount
        discountAmount
        unitOfMeasure
        productCode
        commodityCode
        description
        url
        itemType
        imageUrl
        upc {
          upcCode
          upcType
        }
      }
      refunds {
        id
        legacyId
        createdAt
        orderId
        status
        merchantAccountId
        source
        surchargeAmount
        paymentInitiatedAt
        merchantId
      }
      partialCaptureDetails {
        __typename
        ... on ParentAuthorization {
          totalAmountAuthorized {
            value
            currencyCode
          }
        }
      }
      disputes {
        id
        legacyId
        caseNumber
        createdAt
        receivedDate
        referenceNumber
        responseDeadline
        replyByDate
        type
        status
        protectionLevel
        preDisputeProgram
        remainingFileEvidenceStorage
      }
      facilitatorDetails {
        oauthApplication {
          clientId
          name
        }
      }
      disbursementDetails {
        date
        amount {
          value
          currencyCode
        }
        exchangeRate
        fundsHeld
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
        phone {
          countryPhoneCode
          phoneNumber
          extensionNumber
        }
      }
      authorizationAdjustments {
        amount {
          value
          currencyCode
        }
        successful
        timestamp
        processorResponse {
          legacyCode
          message
          declineType
        }
      }
      retried
      upcomingRetryDate
      installmentDetails {
        count
        installments {
          id
          projectedDisbursementDate
          actualDisbursementDate
          amount
        }
      }
      paymentInitiatedAt
      processingMode
      partiallyAuthorized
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
