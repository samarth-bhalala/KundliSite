self.addEventListener("push", event => {
    let data = {};
    try {
        data = event.data ? event.data.json() : {};
    } catch {
        data = { body: event.data ? event.data.text() : "" };
    }

    event.waitUntil(self.registration.showNotification(data.title || "KundliSite", {
        body: data.body || "There is an update for your Kundli orders.",
        data: { url: data.url || "/Admin" }
    }));
});

self.addEventListener("notificationclick", event => {
    event.notification.close();
    const target = new URL(event.notification.data?.url || "/Admin", self.location.origin).href;
    event.waitUntil(clients.matchAll({ type: "window", includeUncontrolled: true }).then(windows => {
        const existing = windows.find(windowClient => windowClient.url === target);
        return existing ? existing.focus() : clients.openWindow(target);
    }));
});
