using CrmService.AppSetting;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Tooling.Connector;
using System;

namespace CrmService.CrmHelper
{
    public class CrmServiceSingleton : IDisposable
    {
        private static CrmServiceSingleton _serviceInstance;
        private IOrganizationService _organizationService;
        private Guid _controlID;
        private static object _lockObject = new object();

        public IOrganizationService OrganizationService
        {
            get { return _organizationService; }
        }

        public Guid ControlID
        {
            get { return _controlID; }
        }

        private CrmServiceSingleton(Guid controlID, IOrganizationService organizationService)
        {
            _organizationService = organizationService;
            _controlID = controlID;
        }

        public static CrmServiceSingleton GetService()
        {
            if (_serviceInstance == null)
            {
                lock (_lockObject)
                {
                    if (_serviceInstance == null)
                        _serviceInstance = new CrmServiceSingleton(Guid.NewGuid(), GetCrmServiceAppUser());
                }
            }

            return _serviceInstance;
        }

        public static CrmServiceSingleton GetOnPremService()
        {
            if (_serviceInstance == null)
            {
                lock (_lockObject)
                {
                    if (_serviceInstance == null)
                        _serviceInstance = new CrmServiceSingleton(Guid.NewGuid(), GetCrmServiceOnPremUser());
                }
            }

            return _serviceInstance;
        }

        private static IOrganizationService GetCrmServiceAppUser()
        {
            try
            {
                var organizationUri = appKeys.GetOrganizationUri;
                var clientId = appKeys.GetClientId;
                var clientSecret = appKeys.GetClientSecret;

                var crmConnectionString = $@"AuthType=ClientSecret;Url={organizationUri};ClientId={clientId};ClientSecret={clientSecret}";
                CrmServiceClient crmConn = new CrmServiceClient(crmConnectionString);

                var organizationService = crmConn.OrganizationWebProxyClient != null
                    ? (IOrganizationService)crmConn.OrganizationWebProxyClient
                    : crmConn.OrganizationServiceProxy;

                return organizationService;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // YENİ METOT: Dynamics 365 On-Premise v9 username/password ile bağlantı
        private static IOrganizationService GetCrmServiceOnPremUser()
        {
            try
            {
                var organizationUri = appKeys.GetOnPremOrganizationUri;   // örn: http://crmserver/OrgName/XRMServices/2011/Organization.svc
                var domain = appKeys.GetOnPremDomain;                     // örn: CONTOSO
                var username = appKeys.GetOnPremUsername;                 // örn: crmuser
                var password = appKeys.GetOnPremPassword;                 // örn: 123456

                var crmConnectionString =
                    $@"AuthType=AD;Url={organizationUri};Domain={domain};Username={username};Password={password}";

                CrmServiceClient crmConn = new CrmServiceClient(crmConnectionString);

                if (!crmConn.IsReady)
                {
                    throw new Exception("CRM On-Prem bağlantısı kurulamadı. Detay: " + crmConn.LastCrmError);
                }

                var organizationService = crmConn.OrganizationWebProxyClient != null
                    ? (IOrganizationService)crmConn.OrganizationWebProxyClient
                    : crmConn.OrganizationServiceProxy;

                return organizationService;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void Dispose()
        {
            _organizationService = null;
            _serviceInstance = null;
        }
    }
}
