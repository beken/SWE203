{   // block: keeps these names out of the global scope (remember the 'timer' conflict)
    const notificationConnection = new signalR.HubConnectionBuilder()
        .withUrl("/notificationHub")
        .withAutomaticReconnect()
        .build();

    notificationConnection.on("Notify", (message, url) => {
        const note = document.createElement("a");
        note.href = url;
        note.className = "alert alert-info d-block shadow mb-2";
        note.textContent = message;
        document.getElementById("notifications").appendChild(note);
        setTimeout(() => note.remove(), 6000);        // hide after 6 s
    });

    notificationConnection.start().catch(err => console.error(err));
}