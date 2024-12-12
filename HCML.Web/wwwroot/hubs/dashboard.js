var connection = new signalR.HubConnectionBuilder().withUrl("/notificationhub").build();

connection.on("Notification", function (title, message) {
   
    toastr["info"](message,title );
});

connection.on("Success", function (title, message) {
    //toastr["success"](message);
    notifyMe(message);
});



connection.on("Error", function (title, message) {
 
    toastr["error"](message, title);
});
connection.start().then(function () {
   
    console.log('hub connected');
}).catch(function (err) {
    return console.error(err.toString());
});


function notifyMe(message) {
    // Let's check if the browser supports notifications
    if (!("Notification" in window)) {
        alert("This browser does not support desktop notification");
    }

    // Let's check whether notification permissions have already been granted
    else if (Notification.permission === "granted") {
        // If it's okay let's create a notification
        var notification = new Notification(message);
    }

    // Otherwise, we need to ask the user for permission
    else if (Notification.permission !== "denied") {
        Notification.requestPermission().then(function (permission) {
            // If the user accepts, let's create a notification
            if (permission === "granted") {
                var notification = new Notification(message);
            }
        });
    }

    // At last, if the user has denied notifications, and you
    // want to be respectful there is no need to bother them any more.
}