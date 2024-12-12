// var hubProxy = $.connection.clockHub;

function startTime() {
    const weekday = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
    const months = ["January", "February", "March", "April","May","June","July","August","September","October","November","December"]
    const today = new Date();
    let day = weekday[today.getDay()];
    let date = today.getDate();
    let mon = months[today.getMonth()];
    let year = today.getFullYear();
    let h = today.getHours();
    let m = today.getMinutes();
    let s = today.getSeconds();
    m = checkTime(m);
    s = checkTime(s);
    document.getElementById('clock').innerHTML = day + ", "+date+" " + mon + " " + year+"  "+ h + ":" + m + ":" + s;
    setTimeout(startTime, 1000);
}

function checkTime(i) {
    if (i < 10) { i = "0" + i };  // add zero in front of numbers < 10
    return i;
}
//var connection = new signalR.HubConnectionBuilder().withUrl("/timenotificationhub").build();

//connection.on("setTime", function (time) {
//    let clock = document.getElementById("clock");
//    clock.innerHTML= time;
//});



//connection.start().then(function () {
//    let countryZone = Intl.DateTimeFormat().resolvedOptions().timeZone;
//    setInterval(function () {
//        connection.invoke("GetTime",countryZone).catch(function(err){
//            return console.error(err.toString());
//        });
//    }, 10000);
//    console.log('time notification hub connected');
//}).catch(function (err) {
//    return console.error(err.toString());
//});

