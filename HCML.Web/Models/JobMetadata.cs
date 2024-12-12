using Quartz;
using System;
using System.Collections.Generic;

namespace HCML.Web.Models
{
    public class JobMetadata
    {
        public Guid JobId { get; set; }
        public Type JobType { get; }
        public string JobName { get; }
        public string CronExpression { get; }
        public JobMetadata(Guid Id, Type jobType, string jobName,
        string cronExpression)
        {
            JobId = Id;
            JobType = jobType;
            JobName = jobName;
            CronExpression = cronExpression;
        }
    }

    public class TriggerMetaData
    {

        public Dictionary<string, TriggerStatus> States { get;set;} = new Dictionary<string, TriggerStatus>();

    }
    public class TriggerStatus
    {
        public TriggerStatus(TriggerState state, DateTimeOffset time)
        {
            State = state;
            NextFireTime = time;
        }

        public TriggerState State { get;set;}
        public DateTimeOffset NextFireTime { get;set;}
    }


}