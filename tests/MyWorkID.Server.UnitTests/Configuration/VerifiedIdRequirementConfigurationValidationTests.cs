using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MyWorkID.Server.Options;
using MyWorkID.Server.UnitTests.TestModels;

namespace MyWorkID.Server.UnitTests.Configuration
{
    public class VerifiedIdRequirementConfigurationValidationTests
    {
        [Theory]
        [MemberData(nameof(GetTestConfigurations))]
        public void ValidateVerifiedIdRequirementConfigOptions(TestConfigurationSection testConfiguration, Type? expectedExceptionType, string? expectedErrorMessage)
        {
            var configurationData = testConfiguration.ToKeyValuePairs();
            ServiceProvider serviceProvider = ConfigurationTestsHelper
                .ConfigureOptions<VerifiedIdRequirementOptions>(configurationData, VerifiedIdRequirementOptions.SectionName, sectionRequired: false);

            if (expectedExceptionType != null)
            {
                var exception = Assert.Throws(expectedExceptionType, () =>
                {
                    _ = serviceProvider.GetRequiredService<IOptions<VerifiedIdRequirementOptions>>().Value;
                });

                Assert.Contains("DataAnnotation validation failed", exception.Message);
                Assert.Contains(expectedErrorMessage!, exception.Message);
            }
            else
            {
                var options = serviceProvider.GetRequiredService<IOptions<VerifiedIdRequirementOptions>>().Value;
                Assert.NotNull(options);
            }
        }

        [Fact]
        public void EmptySection_IsDisabledAndRequiresVerificationPerAction()
        {
            ServiceProvider serviceProvider = ConfigurationTestsHelper
                .ConfigureOptions<VerifiedIdRequirementOptions>([], VerifiedIdRequirementOptions.SectionName, sectionRequired: false);

            var options = serviceProvider.GetRequiredService<IOptions<VerifiedIdRequirementOptions>>().Value;

            Assert.False(options.RequirementEnabled);
            Assert.Equal(0, options.RequirementValidityInMinutes);
            Assert.True(options.RequiresVerificationPerAction);
            Assert.Equal(TimeSpan.FromMinutes(VerifiedIdRequirementOptions.PER_ACTION_VERIFICATION_WINDOW_IN_MINUTES), options.Validity);
        }

        [Fact]
        public void ConfiguredSection_BindsEnabledAndValidity()
        {
            var configurationData = TestConfigurationSection.Create(
                ("VerifiedId:RequirementEnabled", "true"),
                ("VerifiedId:RequirementValidityInMinutes", "90")
            ).ToKeyValuePairs();
            ServiceProvider serviceProvider = ConfigurationTestsHelper
                .ConfigureOptions<VerifiedIdRequirementOptions>(configurationData, VerifiedIdRequirementOptions.SectionName, sectionRequired: false);

            var options = serviceProvider.GetRequiredService<IOptions<VerifiedIdRequirementOptions>>().Value;

            Assert.True(options.RequirementEnabled);
            Assert.Equal(90, options.RequirementValidityInMinutes);
            Assert.False(options.RequiresVerificationPerAction);
            Assert.Equal(TimeSpan.FromMinutes(90), options.Validity);
        }

        public static TheoryData<TestConfigurationSection, Type?, string?> GetTestConfigurations()
        {
            return new TheoryData<TestConfigurationSection, Type?, string?>
            {
                // Empty section: feature disabled, defaults apply
                {
                    TestConfigurationSection.Create(),
                    null,
                    null
                },
                {
                    TestConfigurationSection.Create(
                        ("VerifiedId:RequirementEnabled", "false")
                    ),
                    null,
                    null
                },
                {
                    TestConfigurationSection.Create(
                        ("VerifiedId:RequirementEnabled", "true"),
                        ("VerifiedId:RequirementValidityInMinutes", "1")
                    ),
                    null,
                    null
                },
                {
                    TestConfigurationSection.Create(
                        ("VerifiedId:RequirementEnabled", "true"),
                        ("VerifiedId:RequirementValidityInMinutes", "10080")
                    ),
                    null,
                    null
                },
                // 0 requires a verification for every action
                {
                    TestConfigurationSection.Create(
                        ("VerifiedId:RequirementEnabled", "true"),
                        ("VerifiedId:RequirementValidityInMinutes", "0")
                    ),
                    null,
                    null
                },
                {
                    TestConfigurationSection.Create(
                        ("VerifiedId:RequirementValidityInMinutes", "-1")
                    ),
                    typeof(OptionsValidationException),
                    "The field 'RequirementValidityInMinutes' must be zero or a positive number of minutes."
                },
                {
                    TestConfigurationSection.Create(
                        ("VerifiedId:RequirementValidityInMinutes", "-5")
                    ),
                    typeof(OptionsValidationException),
                    "The field 'RequirementValidityInMinutes' must be zero or a positive number of minutes."
                }
            };
        }
    }
}
