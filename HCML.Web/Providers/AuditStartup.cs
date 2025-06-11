using Audit.Core;
using Audit.Mvc;
using HCML.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace HCML.Web.Providers
{
    public static class AuditStartup
    {
        private const string CorrelationIdField = "CorrelationId";

        /// <summary>
        /// Add the global audit filter to the MVC pipeline
        /// </summary>
        public static MvcOptions AddAudit(this MvcOptions mvcOptions)
        {
            mvcOptions?.Filters.Add(new AuditAttribute()
            {
                EventTypeName = "MVC:{verb}:{controller}:{action}",
                IncludeHeaders = true,
                IncludeModel = true,
                IncludeRequestBody = true,
                IncludeResponseBody = true
            });
            return mvcOptions;
        }

        /// <summary>
        /// Global Audit configuration
        /// </summary>
        public static IServiceCollection ConfigureAudit(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            var appsettting = configuration.GetRequiredSection(AimsAppSetting.SectionName)
                .Get<AimsAppSetting>();

            var settings = new JsonSerializerSettings()
            {
                TypeNameHandling = TypeNameHandling.All
            };
            // TODO: Configure the audit data provider and options. For more info see https://github.com/thepirat000/Audit.NET#data-providers.
            Audit.Core.Configuration.Setup()
                .JsonNewtonsoftAdapter(settings)
                .UseSqlServer(config=>config
                    .ConnectionString(appsettting.AIMSDBConnectionString)
                    .TableName("Event")
                     .IdColumnName("EventId")
        .JsonColumnName("JsonData")
        .LastUpdatedColumnName("LastUpdatedDate")
        .CustomColumn("EventType", ev => ev?.EventType)
        .CustomColumn("User", ev => ev?.GetMvcAuditAction()?.UserName??string.Empty))
                .WithCreationPolicy(EventCreationPolicy.InsertOnEnd);

            //Audit.Core.Configuration.JsonSettings = new JsonSerializerSettings()
            //{
            //    NullValueHandling = NullValueHandling.Ignore,
            //    TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full,
            //    Converters = new List<JsonConverter>() { new MyStreamConverter() }
            //};
            //Audit.Core.Configuration.Setup().UseFileLogProvider(_ => _
            //        .Directory(@"C:\Temp")
            //        .FilenameBuilder(ev =>
            //            $"{ev.StartDate:yyyyMMddHHmmssffff}_{ev.CustomFields[CorrelationIdField]?.ToString().Replace(':', '_')}.json"))
            //    .WithCreationPolicy(EventCreationPolicy.InsertOnEnd);

            return serviceCollection;
        }

        /// <summary>
        /// Add a RequestId so the audit events can be grouped per request
        /// </summary>
        public static void UseAuditCorrelationId(this IApplicationBuilder app, IHttpContextAccessor ctxAccesor)
        {
            Configuration.AddCustomAction(ActionType.OnScopeCreated, scope =>
            {
                var httpContext = ctxAccesor.HttpContext;
                scope.Event.CustomFields[CorrelationIdField] = httpContext.TraceIdentifier;
            });
        }
    }
}
