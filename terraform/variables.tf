# General
variable "tenant_id" {
  type = string
}
variable "subscription_id" {
  type = string
}
variable "resource_group_name" {
  type    = string
  default = "rg-MyWorkID"
}
variable "resource_location" {
  type    = string
  default = "westeurope"
}

# Flags
variable "skip_actions_requiring_global_admin" {
  description = "Skip actions that require global admin permissions. If set to true you will have to set some settings, like the permission grants, manually. NOTE: If this ever was set to false a change to true will result in the previously set permissions being removed"
  type        = bool
  default     = false
}
variable "skip_creation_backend_access_groups" {
  type        = bool
  description = "Value to determine if the backend access groups should be created automatically or if this action should be skipped"
  default     = false
}
variable "enable_auto_update" {
  type        = bool
  description = "Decides wether the backend should be updated automatically. If set to false the backend will not be updated automatically. If set to true the backend will be updated automatically. NOTE: If this ever was set to false a change to true will result in the backend being recreated automatically"
  default     = true
}
variable "allow_credential_operations_for_privileged_users" {
  type        = bool
  description = "Allow credential operations for privileged users. If set to true, users with privileged roles (e.g. Global Admin or User Admin) can perform credential operations like create TAP and reset password"
  default     = false
}

# AppService
variable "api_name" {
  type        = string
  description = "Name of the AppService that hosts the api. Note this has to be globally unique."
}
variable "custom_domains" {
  type        = list(string)
  default     = []
  description = "OPTIONAL: List of custom domains for MyWorkID. Must be configured at a later time. NOTE: If specified the VerifiedId callbacks will always use the first domain in the list."
}

# AppRegistrations
variable "backed_appreg_name" {
  type        = string
  default     = "ar-MyWorkID-backend"
  description = "Name of the AppRegistration that is used by the backend"
}
variable "frontend_appreg_name" {
  type        = string
  default     = "ar-MyWorkID-frontend"
  description = "Name of the AppRegistration that is used by the frontend"
}

# AuthContexts
variable "dismiss_user_risk_auth_context_id" {
  type        = string
  description = "AuthContext Id configured that is challenged for the dismissUser action"
}
variable "generate_tap_auth_context_id" {
  type        = string
  description = "AuthContext Id configured that is challenged for the generateTAP action"
}
variable "reset_password_auth_context_id" {
  type        = string
  description = "AuthContext Id configured that is challenged for the resetPassword action"
}

# VerifiedId
variable "verified_id_jwt_signing_key_secret_name" {
  type        = string
  description = "KeyVault secret name for the signing key of the jwt used int the verifiedId callbacks"
  default     = "VerifiedId-JwtSigningKey"
}
variable "verified_id_decentralized_identifier_secret_name" {
  type        = string
  description = "KeyVault secret name for the Decentralized identifier of the tenant (https://learn.microsoft.com/en-us/entra/verified-id/verifiable-credentials-configure-verifier#gather-tenant-details-to-set-up-your-sample-application)"
  default     = "VerifiedId-DecentralizedIdentifier"
}
variable "verified_id_verify_security_attribute_set" {
  type        = string
  description = "The name of the custom security attribute set where the last verified date should be stored."
  default     = "MyWorkID"
}
variable "verified_id_verify_security_attribute" {
  type        = string
  description = "The name of the custom security attribute where the last verified date should be stored."
  default     = "lastVerifiedFaceCheck"
}
variable "verified_id_face_match_confidence_threshold" {
  type        = number
  description = "The minimum confidence threshold for face match verification."
  default     = 70
  validation {
    condition = (
      var.verified_id_face_match_confidence_threshold >= 50 &&
      var.verified_id_face_match_confidence_threshold <= 100
    )
    error_message = "Must be between 50 and 100 (inclusive)."
  }
}

# VerifiedId requirement (optional, non-breaking: disabled by default)
variable "verified_id_requirement_enabled" {
  type        = bool
  description = "Optional. When true, users must complete a Verified ID face check (within verified_id_validity_in_minutes, or for every action when it is not set) before they can reset their password, create a TAP or dismiss their user risk. The timestamp of the last verification is read from the custom security attribute configured via verified_id_verify_security_attribute_set / verified_id_verify_security_attribute. Defaults to false (feature disabled, existing behavior)."
  default     = false
  nullable    = false
}

variable "verified_id_validity_in_minutes" {
  type        = number
  description = "Optional. How long (in minutes) a successful Verified ID face check counts as recent. Only relevant when verified_id_requirement_enabled = true. When not set or 0, every action requires its own face check, which has to be used within 10 minutes."
  default     = null
  nullable    = true
  validation {
    condition     = var.verified_id_validity_in_minutes == null ? true : var.verified_id_validity_in_minutes >= 0
    error_message = "Must be null, 0 or a positive number of minutes."
  }
}

# Frontend
variable "custom_css_url" {
  type        = string
  description = "Optional URL to a custom CSS file that will be loaded by the frontend. Must be a publicly accessible HTTPS URL ending in .css"
  default     = null
  nullable    = true
}

variable "app_title" {
  type        = string
  description = "Optional custom title for the application that will be displayed in the browser tab and header"
  default     = null
  nullable    = true
}

variable "favicon_url" {
  type        = string
  description = "Optional URL to a custom favicon that will be displayed in the browser tab. Must be a publicly accessible URL"
  default     = null
  nullable    = true
}

variable "help_url" {
  type        = string
  description = "Optional URL to a help page. When set, a help icon is shown in the header that links to this URL. Must be a publicly accessible HTTPS URL"
  default     = null
  nullable    = true
}

# UserRiskState settings
variable "max_dismissible_risk_level" {
  type        = string
  description = "Optional override for the maximum risk level a user may dismiss themselves. One of: Low, Medium, High. Defaults to Low when not set."
  default     = null
  nullable    = true
  validation {
    condition     = var.max_dismissible_risk_level == null || contains(["Low", "Medium", "High"], var.max_dismissible_risk_level)
    error_message = "Must be null or one of: Low, Medium, High."
  }
}

# Tap settings
variable "tap_lifetime_in_minutes" {
  type        = number
  description = "Optional override for the TAP lifetime (in minutes). Graph API enforces 60-480 minutes. Note: Official Microsoft documentation may differ, but actual API validation requires this range."
  default     = null
  nullable    = true
  validation {
    condition = var.tap_lifetime_in_minutes == null || (
      var.tap_lifetime_in_minutes >= 60 &&
      var.tap_lifetime_in_minutes <= 480
    )
    error_message = "Must be null or between 60 and 480 (inclusive). Note: Official documentation may show different ranges, but Graph API enforces 60-480."
  }
}

variable "tap_is_usable_once" {
  type        = bool
  description = "Optional override deciding whether generated TAPs can be used only once."
  default     = null
  nullable    = true
}

# Backend Access Groups
variable "backend_access_group_names" {
  type = object({
    create_tap        = optional(string, "sec - MyWorkID - Create TAP")
    dismiss_user_risk = optional(string, "sec - MyWorkID - Dismiss User Risk")
    password_reset    = optional(string, "sec - MyWorkID - Password Reset")
    validate_identity = optional(string, "sec - MyWorkID - Validate Identity")
  })
  default     = {}
  description = "Values for the backend access group names. Only relevant if skip_creation_backend_access_groups = false"
}

# Dev
variable "is_dev" {
  type    = bool
  default = false
}
variable "dev_redirect_url" {
  type    = set(string)
  default = []
}
