$(document).ready(function () {
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/notificationHub")
        .withAutomaticReconnect([0, 2000, 5000, 10000])
        .configureLogging(signalR.LogLevel.Information)
        .build();

    let countdownInterval;

    // Function to start SignalR connection
    async function startConnection() {
        try {
            await connection.start();
            console.log("✅ Connected to SignalR");
        } catch (err) {
            console.error("❌ SignalR Connection Error:", err);
            setTimeout(startConnection, 5000); // Retry after 5 seconds
        }
    }
    connection.serverTimeoutInMilliseconds = 120000;  // 120 seconds (2 minutes) - must match server ClientTimeoutInterval
    connection.keepAliveIntervalInMilliseconds = 15000;  // 15 seconds - must match server KeepAliveInterval
    // Listen for disconnection and retry connection
    connection.onclose(async () => {
        console.warn("⚠️ SignalR connection lost. Attempting to reconnect...");
        await new Promise(resolve => setTimeout(resolve, 5000));
        startConnection();
    });

    // Listen for incoming session expiry notifications
    connection.on("ReceiveNotification", function (data) {
        if (data.sessionType == 1) {
            // Save session expiry data to localStorage to sync across tabs
            localStorage.setItem("sessionExpiry", JSON.stringify({
                expirationTime: data.sessionExpirationTime,
                timestamp: Date.now()
            }));

            // Start countdown in the current tab
            startCountdown(data.sessionExpirationTime);
        }
    });

    // Listen for localStorage changes (sync across multiple tabs)
    window.addEventListener("storage", function (event) {
        if (event.key === "sessionExpiry" && event.newValue) {
            const sessionData = JSON.parse(event.newValue);
            startCountdown(sessionData.expirationTime);
        }

        if (event.key === "stopCountdown" && event.newValue === "true") {
            stopCountdown();
            $('#session-expiry-modal').modal('hide');
        }
    });

    // Function to show the session expiry modal and start the countdown
    function startCountdown(expirationTime) {
        $('#session-expiry-modal').modal('show');

        let timeLeft = expirationTime;
        countdownInterval = setInterval(function () {
            timeLeft -= 1;

            if (timeLeft <= 0) {
                stopCountdown();
                window.location.href = '/Home/Logout'; // Redirect if session expires
            } else {
                let minutes = Math.floor(timeLeft / 60);
                let seconds = timeLeft % 60;
                $('#countdown').text(`${minutes}m ${seconds}s`);
            }
        }, 1000);
    }

    // Function to stop the countdown timer
    function stopCountdown() {
        if (countdownInterval) {
            clearInterval(countdownInterval);
            countdownInterval = null;
        }
    }

    // Start SignalR connection
    startConnection();

    // Stay signed in (Keep session alive)
    $('#stay-signed-in').click(function () {
        stopCountdown();
        $('#session-expiry-modal').modal('hide');

        // Notify other tabs to stop countdown
        localStorage.setItem("stopCountdown", "true");

        // Clear the localStorage flag after 100ms
        setTimeout(() => localStorage.removeItem("stopCountdown"), 100);

        window.location.reload(); // Refresh to reset session
    });

    // Cancel session (Logout)
    $('#cancel-popup').click(function () {
        stopCountdown();
        $('#session-expiry-modal').modal('hide');

        // Notify other tabs to stop countdown
        localStorage.setItem("stopCountdown", "true");

        // Clear the localStorage flag after 100ms
        setTimeout(() => localStorage.removeItem("stopCountdown"), 100);

        window.location.href = '/Home/Logout'; // Redirect to logout
    });
});
