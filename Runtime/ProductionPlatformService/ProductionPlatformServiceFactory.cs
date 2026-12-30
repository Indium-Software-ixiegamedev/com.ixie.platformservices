using PlatformServices.AppCheck;
using PlatformServices.Core;
using PlatformServices.Iap;
using PlatformServices.Integrity;
using UnityEngine;

namespace PlatformServices.Production
{
    /// <summary>Composes production platform features and their initialization dependencies.</summary>
    public sealed class ProductionPlatformServiceFactory
    {
        private string googleWebClientId;
        private bool enableIntegrityCheck = true;
        private IntegrityConfiguration integrityConfiguration;
        private AppCheckConfiguration appCheckConfiguration;
        private IapProductCatalog iapProductCatalog;
        private IReceiptValidator receiptValidator;

        /// <summary>Configures Firebase Authentication; used only when the Auth module is enabled.</summary>
        public ProductionPlatformServiceFactory ConfigureAuth(string googleWebClientId)
        {
            this.googleWebClientId = googleWebClientId;
            return this;
        }

        /// <summary>
        /// Configures the integrity check, which is enabled by default. Disabling it omits both Integrity and App Check.
        /// A null <paramref name="configuration"/> expects the running application's identifier.
        /// </summary>
        public ProductionPlatformServiceFactory ConfigureIntegrity(bool enableIntegrityCheck,
            IntegrityConfiguration configuration = null)
        {
            this.enableIntegrityCheck = enableIntegrityCheck;
            integrityConfiguration = configuration;
            return this;
        }

        /// <summary>Configures Firebase App Check; used only when the App Check module and the integrity check are enabled.</summary>
        public ProductionPlatformServiceFactory ConfigureAppCheck(AppCheckConfiguration configuration)
        {
            appCheckConfiguration = configuration;
            return this;
        }

        /// <summary>
        /// Configures IAP; used only when the IAP service is enabled. A null <paramref name="receiptValidator"/>
        /// selects the default validator when Firebase Cloud Functions is enabled.
        /// </summary>
        public ProductionPlatformServiceFactory ConfigureIap(IapProductCatalog productCatalog,
            IReceiptValidator receiptValidator = null)
        {
            iapProductCatalog = productCatalog;
            this.receiptValidator = receiptValidator;
            return this;
        }

        /// <summary>
        /// Creates the production platform composition. Integrity is registered first, then every installer
        /// contributed by an enabled optional assembly (Firebase, Unity IAP) in installer order.
        /// IAP is registered only when the IAP service is enabled in Project Settings, a catalog is supplied, and a receipt
        /// validator is available (supplied, or the default when Firebase Cloud Functions is enabled).
        /// </summary>
        public PlatformServiceCore CreateProduction()
        {
            PlatformServiceCore platform = new PlatformServiceCore(new UnityLogService());

            // Installers may modify the options, so each composition gets its own instance.
            PlatformServiceOptions options = new PlatformServiceOptions
            {
                GoogleWebClientId = googleWebClientId,
                EnableIntegrityCheck = enableIntegrityCheck,
                IntegrityConfiguration = integrityConfiguration ?? new IntegrityConfiguration
                {
                    ExpectedApplicationIdentifier = Application.identifier
                },
                AppCheckConfiguration = appCheckConfiguration ?? new AppCheckConfiguration(),
                IapProductCatalog = iapProductCatalog,
                ReceiptValidator = receiptValidator
            };

            if (enableIntegrityCheck)
                platform.RegisterFeature(new IntegrityService(options.IntegrityConfiguration));

            foreach (IPlatformFeatureInstaller installer in PlatformFeatureInstallerRegistry.GetInstallers())
                installer.Install(platform, options);

            return platform;
        }
    }
}
