using Casper.Library.Services;

namespace CP.Report.Presentation.Configurations
{
    public static class ConfigAppFolder
    {
        public static void AddWebServicesExtension(this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
        {
            services.AddExcelService(configuration);
            services.AddAppFoldersAndConfigs(configuration, environment);

        }

        //public static IServiceCollection AddAppFoldersAndConfigs(
        //    this IServiceCollection services,
        //    IConfiguration config,
        //    IWebHostEnvironment env)
        //{
        //    //exportUtils
        //    services.AddSingleton<IExportUtil, ExportUtil>(sp =>
        //    {
        //        var config = sp.GetRequiredService<IConfiguration>()
        //           .GetSection("ExportTemplates")
        //           .Get<Dictionary<string, string>>() ?? new();

        //        var exportUtil = new ExportUtil();

        //        foreach (var kv in config)
        //        {
        //            exportUtil.TemplateFiles.Add(kv.Key, kv.Value);
        //        }

        //        return exportUtil;
        //    });

        //    // AppFolders
        //    var appFolders = new AppFolders();

        //    // --- App ---
        //    var webRootPath = config["App:WebRootPath"];
        //    if (string.IsNullOrWhiteSpace(webRootPath))
        //    {
        //        webRootPath = env.WebRootPath;
        //        if (string.IsNullOrWhiteSpace(webRootPath))
        //        {
        //            webRootPath = Path.Combine(env.ContentRootPath, "wwwroot");
        //            Directory.CreateDirectory(webRootPath);
        //        }
        //    }

        //    appFolders.WebRootPath = webRootPath;
        //    appFolders.EnviromentWebRoot = webRootPath;
        //    appFolders.SampleProfileImagesFolder = Path.Combine(webRootPath, "Common", "Images", "SampleProfilePics");
        //    appFolders.WebLogsFolder = Path.Combine(env.ContentRootPath, "App_Data", "Logs");

        //    // --- Image ---
        //    appFolders.ImageRootBaseFolderName = config["Image:BaseFolder"];
        //    appFolders.ImageSocialImageFolderName = config["Image:SocialImageFolder"];
        //    appFolders.ImageGameSettingFolderName = config["Image:ImageGameSettingFolder"];
        //    appFolders.ImageGiftCampaignFolderName = config["Image:ImageGiftCampaignFolderName"];
        //    appFolders.ImageQRImageFolderName = config["Image:QRImageFolder"];
        //    appFolders.ImageRootFolder = Path.Combine(webRootPath, appFolders.ImageRootBaseFolderName);
        //    appFolders.ImageCMSFolderName = "CMS";

        //    // --- Temp download ---
        //    var tempDownload = config["AppFolder:TempDownloads"];
        //    appFolders.ImportFolderName = "Import";
        //    appFolders.TempFileDownloadFolder = !string.IsNullOrWhiteSpace(tempDownload)
        //        ? tempDownload
        //        : Path.Combine(webRootPath, "Temp", "Downloads");

        //    // --- Template ---
        //    appFolders.TemplateFolderName = "Templates";

        //    // Ensure folders exist
        //    Directory.CreateDirectory(appFolders.TempFileDownloadFolder);
        //    Directory.CreateDirectory(Path.Combine(webRootPath, appFolders.TemplateFolderName));
        //    Directory.CreateDirectory(Path.Combine(webRootPath, appFolders.ImportFolderName));
        //    Directory.CreateDirectory(appFolders.ImageRootFolder);

        //    // --- Image config ---
        //    var imageFolder = new ImageFolderConfiguration
        //    {
        //        FolderName = config["Image:BaseFolder"],
        //        VoucherDefaultImageName = Path.Combine(
        //            config["Image:BaseFolder"] ?? "",
        //            "Voucher",
        //            config["Image:DefaultVoucherImageName"] ?? ""
        //        )
        //    };

        //    var isUseExternal = config.GetValue<bool>("Image:UseExternalFolder");
        //    if (isUseExternal)
        //    {
        //        imageFolder.FolderFullPath = Path.Combine(config["Image:ExternalFolderPath"] ?? "", imageFolder.FolderName);
        //    }
        //    else
        //    {
        //        var imageRoot = config["AppFolder:Images"];
        //        if (!string.IsNullOrWhiteSpace(imageRoot))
        //        {
        //            imageFolder.FolderFullPath = imageRoot;
        //            appFolders.ImageRootFolder = imageRoot;
        //        }
        //        else
        //        {
        //            imageFolder.FolderFullPath = Path.Combine(appFolders.WebRootPath, imageFolder.FolderName);
        //        }
        //    }
        //    Directory.CreateDirectory(imageFolder.FolderFullPath);

        //    // --- SMS config ---
        //    var smsConfig = new TakashimayaSMSConfiguration
        //    {
        //        ApiUrl = config["SMSService:Takashimaya:ApiUrl"],
        //        AlternativeApiUrl = config["SMSService:Takashimaya:AlternativeApiUrl"],
        //        AccountName = config["SMSService:Takashimaya:AccountName"],
        //        AccountPassword = config["SMSService:Takashimaya:AccountPassword"],
        //        ServiceID = config["SMSService:Takashimaya:ServiceID"],
        //        CommandCode = config["SMSService:Takashimaya:CommandCode"],
        //        RequestID = config["SMSService:Takashimaya:RequestID"],
        //        MessageType = config["SMSService:Takashimaya:MessageType"],
        //        TotalMessage = config["SMSService:Takashimaya:TotalMessage"],
        //        MessageIndex = config["SMSService:Takashimaya:MessageIndex"],
        //        IsMore = config["SMSService:Takashimaya:IsMore"],
        //        ContentType = config["SMSService:Takashimaya:ContentType"],
        //        TemplatePath = Path.Combine(env.WebRootPath ?? webRootPath, "SMSTemplate")
        //    };

        //    // Đăng ký vào DI
        //    services.AddSingleton<IAppFolders>(appFolders);
        //    services.AddSingleton<IImageFolderConfiguration>(imageFolder);
        //    services.AddSingleton<ITakashimayaSMSConfiguration>(smsConfig);

        //    return services;
        //}
    }
}
