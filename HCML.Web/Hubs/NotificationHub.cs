using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HCML.Web.Hubs
{
    public class NotificationHub : Hub
    {
        internal async Task SendMessage(string title, string message)
        {
            await Clients.All.SendAsync("Notification", title, message);
        }
        internal async Task SendSuccess(string title, string message)
        {
            await Clients.All.SendAsync("Success", $"{title}", message);

        }
        internal async Task SendError(string title, string message)
        {
            await Clients.All.SendAsync("Error", $"[ERROR] {title}", message);

        }
    }
    public class TimeNotificationHub : Hub{
        public async Task GetTime(string countryZone){
            DateTime currentDateTime  = DateTime.Now;
            try {
                DateTime currentDate = DateTime.Now;
                DateTime currentUTC = TimeZoneInfo.ConvertTimeToUtc(currentDate);
                if(countryZone.Contains('/')){
                    countryZone = countryZone.Split('/')[1];
                }
                TimeZoneInfo selectedTimeZone = TimeZoneInfo.FindSystemTimeZoneById(countryZone);
                currentDateTime = TimeZoneInfo.ConvertTimeFromUtc(currentUTC, selectedTimeZone);
                
            }
            catch(TimeZoneNotFoundException){
                currentDateTime  = DateTime.Now;
            }
            catch(Exception){
                 currentDateTime  = DateTime.Now;
            }
            await Clients.Caller.SendAsync("setTime",currentDateTime.ToString("dddd, dd MMMM yyyy HH:mm:ss"));
        }
    }
}
