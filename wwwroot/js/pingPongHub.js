"use strict";
var connection = new
    signalR.HubConnectionBuilder().withUrl("/pingPongHub").build();
connection.on("pong", function () {
    console.log("server says pong");
});
connection.start().then(function () {
    console.log("SignalR started!");
    connection.invoke("Ping").catch(function (err) {
        return console.error(err.toString());
    });
}).catch(function (err) {
    return console.error(err.toString());
});