namespace MyWorkID.Server
{
    public static class Strings
    {
        public const string ERROR_INSUFFICIENT_CLAIMS =
            "The presented access tokens had insufficient claims. Please request for claims requested in the WWW-Authentication header and try again.";
        public const string ERROR_UNABLE_TO_GENERATE_TAP = "Unable to generate TAP";
        public const string VERIFIED_ID_CALLBACK_SCHEMA = "VerifiedIdCallbackSchema";
        public const string VERIFIED_ID_CALLBACK_POLICY = "VerifiedIdCallbackPolicy";
        public const string SIGNALR_WEBHOOK_SCHEMA = "SignalRWebhookSchema";
        public const string USERRISKSTATE_OPENAPI_TAG = "Risk State";
        public const string VERIFIEDID_OPENAPI_TAG = "Verified Id";
        public const string RESET_PASSWORD_OPENAPI_TAG = "Reset Password";
        public const string CREATE_TAP_ROLE = "MyWorkID.CreateTAP";
        public const string RESET_PASSWORD_ROLE = "MyWorkID.PasswordReset";
        public const string DISMISS_USER_RISK_ROLE = "MyWorkID.DismissUserRisk";
        public const string VALIDATE_IDENTITY_ROLE = "MyWorkID.ValidateIdentity";
        public const string PASSWORD_VALIDATION_MISSING_ERROR = "Password is required.";
        public const string PASSWORD_VALIDATION_LENGTH_ERROR =
            "Password must be between 8 and 255 characters.";
        public const string PASSWORD_VALIDATION_SYMBOLS_ERROR =
            "Please use characters from at least 3 of these groups: lowercase, uppercase, digits, special symbols.";
        public const string ERROR_INVALID_BODY =
            "Parsed response resulted in error or null object.";
        public const string ERROR_MISSING_OR_INVALID_SETTINGS_GENERATE_TAP =
            "Missing or invalid AppFunctions:GenerateTap auth context setting.";
        public const string ERROR_MISSING_OR_INVALID_SETTINGS_DISMISS_USER_RISK =
            "Missing or invalid AppFunctions:DismissUserRisk auth context setting.";
        public const string ERROR_MISSING_OR_INVALID_SETTINGS_RESET_PASSWORD =
            "Missing or invalid AppFunctions:ResetPassword auth context setting.";
        public const string ERROR_MISSING_OR_INVALID_SETTINGS_VERIFIED_ID =
            "Missing or invalid configuration for VerifiedId.";
        public const string ERROR_MISSING_OR_INVALID_SETTINGS_VERIFIED_ID_REQUIREMENT =
            "VerifiedId:RequirementEnabled is true but VerifiedId:TargetSecurityAttributeSet / VerifiedId:TargetSecurityAttribute are not configured.";
        public const string ERROR_VERIFIED_ID_VERIFICATION_REQUIRED =
            "This action requires a recent identity verification. Please validate your identity via Verified ID and try again.";
        public const string ERROR_VERIFIED_ID_VERIFICATION_EXPIRED =
            "Your identity verification has expired. Please validate your identity via Verified ID again and retry.";
        public const string ERROR_VERIFIED_ID_VERIFICATION_REQUIRED_PER_ACTION =
            "This action requires a new identity verification every time. Please validate your identity via Verified ID and try again.";
        public const string ERROR_RISK_LEVEL_EXCEEDS_MAX_DISMISSIBLE =
            "The current risk level exceeds the maximum level that can be dismissed via self-service. Please contact your administrator.";
        public const string GRAPH_VERIFIED_ID_LICENSE_ERROR_MESSAGE =
            "Premium features cannot be used until billing is enabled by the admin.";
        public const string PREMIUM_FEATURES_BILLING_MISSING_PROBLEM_DETAIL =
            "Verified Id premium features billing missing.";
        public const string VERIFIED_ID_VERIFIED_EMPLOYEE_CREDENTIAL_TYPE = "VerifiedEmployee";

        /// <summary>
        /// Claim of the directory-based <c>VerifiedEmployee</c> credential that carries the user's
        /// userPrincipalName. The credential has no claim named <c>userPrincipalName</c>.
        /// </summary>
        public const string VERIFIED_ID_USER_PRINCIPAL_NAME_CLAIM = "revocationId";

        /// <summary>
        /// Prefix of verification timestamps that were written after the presented credential was
        /// bound to the signed-in user. Timestamps without this prefix were written by an earlier
        /// version that did not check the credential's identity and must not be trusted.
        /// </summary>
        public const string VERIFIED_ID_BOUND_TIMESTAMP_PREFIX = "bound-v1:";

        /// <summary>
        /// Prefix of the value written once a verification was used for an action while every action
        /// requires its own verification. The value is followed by the time the verification was used.
        /// It deliberately differs from <see cref="VERIFIED_ID_BOUND_TIMESTAMP_PREFIX"/>, so a used
        /// verification is no longer recognized as a verification.
        /// </summary>
        public const string VERIFIED_ID_USED_TIMESTAMP_PREFIX = "used-v1:";

        /// <summary>
        /// Separates the verification timestamp from the action the verification is bound to,
        /// e.g. <c>bound-v1:2026-11-18T09:00:00.0000000Z;DismissUserRisk</c>.
        /// </summary>
        public const char VERIFIED_ID_ACTION_SEPARATOR = ';';

        /// <summary>
        /// Claim of the Verified ID callback token that carries the action the verification was started for.
        /// </summary>
        public const string VERIFIED_ID_ACTION_CLAIM = "verifiedIdAction";
        public const string ERROR_VERIFIED_ID_UNKNOWN_ACTION =
            "The requested action is not a known Verified ID action.";
        public const string ERROR_VERIFIED_ID_CREDENTIAL_NOT_BOUND_TO_USER =
            "The presented credential does not belong to the signed-in user.";
    }
}
