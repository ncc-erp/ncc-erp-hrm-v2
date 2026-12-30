using Abp.Authorization;
using Abp.Net.Mail;
using Abp.Runtime.Session;
using AutoMapper.Configuration;
using HRMv2.Authorization;
using HRMv2.Configuration.Dto;
using HRMv2.Constants;
using HRMv2.Manager.Notifications.NotifyToChannel;
using HRMv2.Manager.Notifications.NotifyToChannel.Dto;
using HRMv2.MMN;
using HRMv2.WebServices;
using HRMv2.WebServices.Dto;
using HRMv2.WebServices.Finfast;
using HRMv2.WebServices.IMS;
using HRMv2.WebServices.Project;
using HRMv2.WebServices.Talent;
using HRMv2.WebServices.Timesheet;
using HRMv2.WebServices.Timesheet.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace HRMv2.Configuration
{
    [AbpAuthorize]
    public class ConfigurationAppService : HRMv2AppServiceBase, IConfigurationAppService
    {
        private readonly Microsoft.Extensions.Configuration.IConfiguration _appConfiguration;
        private readonly TimesheetWebService _timesheetWebService;
        private readonly TalentWebService _talentWebService;
        private readonly ProjectService _projectService;
        private readonly IMSWebService _imsWebService;
        private readonly FinfastWebService _finfastWebService;
        private readonly NotificationService _notificationService;
        private readonly MmnService _mmnService;
        public ConfigurationAppService(Microsoft.Extensions.Configuration.IConfiguration appConfiguration,
            TimesheetWebService timesheetWebService,
            TalentWebService talentWebService,
            ProjectService projectService,
            IMSWebService imsWebService,
            FinfastWebService finfastWebService,
            NotificationService notificationService,
            MmnService mmnService)
        {
            _appConfiguration = appConfiguration;
            _timesheetWebService = timesheetWebService;
            _talentWebService = talentWebService;
            _projectService = projectService;
            _imsWebService = imsWebService;
            _finfastWebService = finfastWebService;
            _notificationService = notificationService;
            _mmnService = mmnService;
        }
        public async Task ChangeUiTheme(ChangeUiThemeInput input)
        {
            await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
        }

        [AbpAuthorize(PermissionNames.Admin_Configuration_WokerAutoUpdateAllEmployeeInfo_View)]
        public async Task<WorkerAutoUpdateAllEmployeeInfoToOtherToolSettingDto> GetAutoUpdateAllEmployeeInfoToOther()
        {
            return new WorkerAutoUpdateAllEmployeeInfoToOtherToolSettingDto
            {
                RunAtHour = await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.AutoUpdateEmployeeInfoToOtherToolAtHour),
                EnableWorkerAutoUpdateAllEmployeeInfoToOtherToolSetting = bool.Parse(await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.EnableWorkerAutoUpdateAllEmployeeInfoToOtherToolSetting)),
            };
        }
       
        [AbpAllowAnonymous]        
        public async Task<LoginSettingDto> GetLoginSetting()
        {
            return new LoginSettingDto
            {
                GoogleClientId = await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.GoogleClientId),
                EnableNormalLogin = bool.Parse(await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.EnableNormalLogin)),
                MezonClientId = _appConfiguration.GetValue<string>("Oauth2Mezon:Client_Id"),
                EnableLoginGoogle = bool.Parse(await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.EnableLoginGoogle)),
                EnableLoginMezon = bool.Parse(await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.EnableLoginMezon))
            };
        }
        [AbpAuthorize(PermissionNames.Admin_Configuration_View)]
        public async Task<ConfigurationDto> GetAllSetting()
        {
            return new ConfigurationDto
            {
                FinfastService = new SettingDto
                {
                    BaseAddress = _appConfiguration.GetValue<string>("FinfastService:BaseAddress"),
                    SecurityCode = _appConfiguration.GetValue<string>("FinfastService:SecurityCode")

                },
                ProjectService = new SettingDto
                {
                    BaseAddress = _appConfiguration.GetValue<string>("ProjectService:BaseAddress"),
                    SecurityCode = _appConfiguration.GetValue<string>("ProjectService:SecurityCode")
                },
                TimesheetService = new SettingDto
                {
                    BaseAddress = _appConfiguration.GetValue<string>("TimesheetService:BaseAddress"),
                    SecurityCode = _appConfiguration.GetValue<string>("TimesheetService:SecurityCode")
                },
                IMSService = new SettingDto
                {
                    BaseAddress = _appConfiguration.GetValue<string>("IMSService:BaseAddress"),
                    SecurityCode = _appConfiguration.GetValue<string>("IMSService:SecurityCode")
                },
                TalentService = new SettingDto
                {
                    BaseAddress = _appConfiguration.GetValue<string>("TalentService:BaseAddress"),
                    SecurityCode = _appConfiguration.GetValue<string>("TalentService:SecurityCode")
                },
                KomuService = new KomuSettingDto
                {
                    BaseAddress = _appConfiguration.GetValue<string>("KomuService:BaseAddress"),
                    SecurityCode = _appConfiguration.GetValue<string>("KomuService:SecurityCode"),
                    EnableNoticeKomu = _appConfiguration.GetValue<string>("KomuService:EnableKomuNotification"),
                    ChannelIdDevMode = _appConfiguration.GetValue<string>("KomuService:ChannelIdDevMode"),
                },
                HRMService = new SettingDto
                {
                    SecurityCode = _appConfiguration.GetValue<string>("App:SecurityCode")
                },
                MezonService = new MezonSettingDto
                {
                    DevModeUrl = _appConfiguration.GetValue<string>("MezonService:DevModeUrl"),
                    EnableMezonNotification = _appConfiguration.GetValue<string>("MezonService:EnableMezonNotification")
                },
                Oauth2Mezon = new Oauth2Mezon
                {
                    Client_Id = _appConfiguration.GetValue<string>("Oauth2Mezon:Client_Id"),
                    Client_Secret = _appConfiguration.GetValue<string>("Oauth2Mezon:Client_Secret"),
                    Grant_Type = _appConfiguration.GetValue<string>("Oauth2Mezon:Grant_Type"),
                    Redirect_URI = _appConfiguration.GetValue<string>("Oauth2Mezon:Redirect_URI"),
                    Url_Oauth2Mezon = _appConfiguration.GetValue<string>("Oauth2Mezon:Url_Oauth2Mezon"),
                    Url_UserInfo = _appConfiguration.GetValue<string>("Oauth2Mezon:Url_UserInfo"),
                },
               BotHRM = new BotHRMSetting
               {
                   BotId = MezonTokenConstant.BotId,
                   BotToken = MezonTokenConstant.BotToken,
                   UrlAuthenticate = MezonTokenConstant.UrlAuthenticate,
                   EmpheralMmnKeyPair = MezonTokenConstant.EphemeralMmnKeyPair
               },
               MmnSetting = new MmnSetting
               {
                   NodeEndpoint = _appConfiguration.GetValue<string>("Mmn:NodeEndpoint"),
                   ZkProveEndpoint = _appConfiguration.GetValue<string>("Mmn:ZkProveEndpoint"),
               }

            };
        }        

        [AbpAuthorize(PermissionNames.Admin_Configuration_LoginSetting_Edit)]
        public async Task<LoginSettingDto> ChangeLoginSetting(LoginSettingDto input)
        {
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.GoogleClientId, input.GoogleClientId);
            return input;


        }

        [AbpAuthorize(PermissionNames.Admin_Configuration_LoginSetting_Edit)]
        public async Task SetLoginSetting(ConfigLoginSetting input)
        {
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.EnableLoginGoogle, input.EnableLoginGoogle.ToString());
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.EnableLoginMezon, input.EnableLoginMezon.ToString());
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.EnableNormalLogin, input.EnableNormalLogin.ToString());
        }
        [AbpAuthorize(PermissionNames.Admin_Configuration_WokerAutoUpdateAllEmployeeInfo_Edit)]
        public async Task<WorkerAutoUpdateAllEmployeeInfoToOtherToolSettingDto> ChangeWorkerAutoUpdateAllEmployeeInfoToOther(WorkerAutoUpdateAllEmployeeInfoToOtherToolSettingDto input)
        {
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.EnableWorkerAutoUpdateAllEmployeeInfoToOtherToolSetting , input.EnableWorkerAutoUpdateAllEmployeeInfoToOtherToolSetting.ToString());
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.AutoUpdateEmployeeInfoToOtherToolAtHour, input.RunAtHour);
            return input;


        }
        Task<string> IConfigurationAppService.ChangeSetting(ConfigurationDto input)
        {
            throw new System.NotImplementedException();
        }

        [HttpGet]
        [AbpAuthorize(PermissionNames.Admin_Configuration_View)]
        public async Task<EmailConfigDto> GetEmailSetting()
        {
            return new EmailConfigDto
            {
                DefaultAddress = await SettingManager.GetSettingValueForApplicationAsync(EmailSettingNames.DefaultFromAddress),
                DisplayName = await SettingManager.GetSettingValueForApplicationAsync(EmailSettingNames.DefaultFromDisplayName),
                Host = await SettingManager.GetSettingValueForApplicationAsync(EmailSettingNames.Smtp.Host),
                Port = await SettingManager.GetSettingValueForApplicationAsync(EmailSettingNames.Smtp.Port),
                UserName = await SettingManager.GetSettingValueForApplicationAsync(EmailSettingNames.Smtp.UserName),
                Password = await SettingManager.GetSettingValueForApplicationAsync(EmailSettingNames.Smtp.Password),
                EnableSsl = await SettingManager.GetSettingValueForApplicationAsync(EmailSettingNames.Smtp.EnableSsl),
                UseDefaultCredentials = await SettingManager.GetSettingValueForApplicationAsync(EmailSettingNames.Smtp.UseDefaultCredentials)
            };
        }

        [HttpPost]        
        [AbpAuthorize(PermissionNames.Admin_Configuration_LoginSetting_Edit)]
        public async Task SetEmailSetting(EmailConfigDto input)
        {
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.DefaultFromAddress, input.DefaultAddress);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.DefaultFromDisplayName, input.DisplayName);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.Host, input.Host);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.Port, input.Port);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.UserName, input.UserName);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.Password, input.Password);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.EnableSsl, input.EnableSsl);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.UseDefaultCredentials, input.UseDefaultCredentials);
        }

       [HttpGet]
       [AbpAuthorize(PermissionNames.Admin_Configuration_View)]
       public GetResultConnectDto CheckConnectToTimesheet()
       {
          return _timesheetWebService.CheckConnectToTimesheet();
       }

       [HttpGet]
       [AbpAuthorize(PermissionNames.Admin_Configuration_View)]
       public GetResultConnectDto CheckConnectToTalent()
       {
           return _talentWebService.CheckConnectToTalent();
       }

       [HttpGet]
       [AbpAuthorize(PermissionNames.Admin_Configuration_View)]
       public GetResultConnectDto CheckConnectToFinfast()
       {
           return _finfastWebService.CheckConnectToFinfast();
       }

       [HttpGet]
       [AbpAuthorize(PermissionNames.Admin_Configuration_View)]
       public GetResultConnectDto CheckConnectToProject()
       {
           return _projectService.CheckConnectToProject();
       }

       [HttpGet]
       [AbpAuthorize(PermissionNames.Admin_Configuration_View)]
       public GetResultConnectDto CheckConnectToIMS()
       {
           return _imsWebService.CheckConnectToIMS();
       }

        [HttpGet]
        [AbpAuthorize(PermissionNames.Admin_Configuration_View)]
        public Task<GetResultConnectDto> CheckConnectToMmnService()
        {
            return _mmnService.CheckHealthMmnClient();
        }

        [HttpGet] 
        [AbpAuthorize(PermissionNames.Admin_Configuration_View)]
        public async Task<NotifyToChannelDto> GetNotifySettings()
        {
            return await _notificationService.GetNotifySettingAsync();
        }

        [HttpPost]
        [AbpAuthorize(PermissionNames.Admin_Configuration_LoginSetting_Edit)]
        public async Task ChangeNotifySettings(NotifyToChannelDto input)
        {
            await _notificationService.ChangeNotifySettingAsync(input);
        }

        [HttpPost]
        [AbpAuthorize(PermissionNames.Admin_Configuration_LoginSetting_Edit)]
        public async Task ChangeNotifyPlatform(NotifyToPlatformDto input)
        {
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.NotifyToPlatform, input.ToPlatform);
        }
    }
}
