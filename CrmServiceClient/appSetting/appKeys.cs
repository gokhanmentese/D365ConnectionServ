using System.Configuration;

namespace CrmService.AppSetting
{
    public static class appKeys
    {
        #region settingFactory

        public static string GetClientId => ConfigurationManager.AppSettings["ClientId"];

        public static string GetClientSecret => ConfigurationManager.AppSettings["ClientSecret"];

        public static string GetOrganizationUri => ConfigurationManager.AppSettings["OrganizationUri"];

        public static string GetOnPremOrganizationUri => ConfigurationManager.AppSettings["OnPremOrganizationUri"];
        public static string GetOnPremDomain => ConfigurationManager.AppSettings["OnPremDomain"];
        public static string GetOnPremUsername => ConfigurationManager.AppSettings["OnPremUsername"];
        public static string GetOnPremPassword => ConfigurationManager.AppSettings["OnPremPassword"];

        #endregion
    }
}
