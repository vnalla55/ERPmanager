using Microsoft.Extensions.Logging;
using Rogue.API.Data;
using Rogue.Common.Models;
using System;
using System.Linq;

namespace Rogue.API.Repository
{
    public interface IEmailSettingsRepo
    {
        /// <summary>
        /// Get emails settings like FromMailAddress,FromMailUsername,Port,Host,EnableSsl.
        /// </summary>
        /// <returns>
        ///The <see cref="EmailSettingsViewModel"/> object.
        /// </returns>
        EmailSettingsViewModel GetEmailSetting();
        AzureEmailSetting GetAzureEmailSettings();
    }

    public class EmailSettingsRepo : IEmailSettingsRepo
    {
        private readonly ILogger<EmailSettingsRepo> _logger;
        public RogueDbContext db;
        private readonly TenantDbContextFactory _tenantDbContextFactory;

        public EmailSettingsRepo(ILogger<EmailSettingsRepo> logger, TenantDbContextFactory tenantDbContextFactory, Guid tenantId)
        {
            _logger = logger;
            _tenantDbContextFactory = tenantDbContextFactory;
            db = _tenantDbContextFactory.Create(tenantId);
        }

        public EmailSettingsViewModel GetEmailSetting()
        {
            try
            {
                EmailSettingsViewModel emailsetting = (from es in db.EmailSettings
                                                       select new EmailSettingsViewModel
                                                       {
                                                           Id = es.Id,
                                                           FromMailAddress = es.FromMailAddress,
                                                           FromMailUsername = es.FromMailUsername,
                                                           FromMailPassword = es.FromMailPassword,
                                                           Port = es.Port,
                                                           Host = es.Host,
                                                           EnableSsl = es.EnableSsl
                                                       }).FirstOrDefault();
                return emailsetting;
            }
            catch (Exception ex)
            {
                _logger.LogError($"EmailSettingsRepo GetEmailSetting - {ex}");
                return null;
            }
        }

        public AzureEmailSetting GetAzureEmailSettings()
        {
            AzureEmailSetting azureEmailSetting = new AzureEmailSetting();
            var setting = db.Setting.ToList();

            azureEmailSetting.TenantId = setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureTenantId")?.Value;
            azureEmailSetting.ClientId = setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureClientId")?.Value;
            azureEmailSetting.ClientSecret = setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureClientSecret")?.Value;
            azureEmailSetting.AccountsReceivablesEmail = setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureAccountsReceivablesEmail")?.Value;
            azureEmailSetting.AccountsPayablesEmail = setting.FirstOrDefault(x => x.SettingOption == "SoloManagerAzureAccountsPayablesEmail")?.Value;
            return azureEmailSetting;
        }
    }
}
