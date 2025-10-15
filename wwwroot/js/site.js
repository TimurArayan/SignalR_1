if (!window.chatConnection) {
    window.chatConnection = new signalR.HubConnectionBuilder()
        .withUrl("/chathub")
        .build();

    const connection = window.chatConnection;
    const messagesList = document.getElementById("messagesList");
    const sendForm = document.getElementById("sendForm");
    const leaveBtn = document.getElementById("leaveRoomBtn");

    const currentUserName = document.body.dataset.user;
    const currentUserRole = document.body.dataset.role;
    const currentUserId = document.body.dataset.userid;
    const roomName = document.body.dataset.roomname;

    const receivedMessageIds = new Set();

    // Новое сообщение
    connection.on("ReceiveMessage", (id, user, message, roomCreatorId, authorRole) => {
        if (receivedMessageIds.has(id)) return;
        receivedMessageIds.add(id);

        const msg = document.createElement("li");
        msg.id = `msg-${id}`;
        msg.className = "mb-2";
        msg.innerHTML = `<strong>${user}:</strong> ${message}`;

        let canDelete = currentUserRole === "Admin" ||
                        user === currentUserName ||
                        (currentUserRole === "Moderator" && authorRole !== "Admin");

        if (canDelete) {
            const btn = document.createElement("button");
            btn.className = "btn btn-sm btn-danger ms-2";
            btn.textContent = "Удалить";
            btn.onclick = () => deleteMessage(id);
            msg.appendChild(btn);
        }

        messagesList.appendChild(msg);
        messagesList.scrollTop = messagesList.scrollHeight;
    });

    // Удаление сообщения
    connection.on("DeleteMessage", (messageId) => {
        const msg = document.getElementById(`msg-${messageId}`);
        if (msg) msg.remove();
    });

    // Системные сообщения (вход/выход)
    connection.on("SystemMessage", (message) => {
        const msg = document.createElement("li");
        msg.className = "mb-2 fst-italic text-muted";
        msg.textContent = message;
        messagesList.appendChild(msg);
        messagesList.scrollTop = messagesList.scrollHeight;
    });

    // Старт подключения
    async function start() {
        try {
            await connection.start();
            await connection.invoke("JoinRoom", roomName, currentUserName);
        } catch (err) {
            console.error(err.toString());
            setTimeout(start, 5000);
        }
    }

    start();

    // Отправка сообщения
    sendForm.addEventListener("submit", e => {
        e.preventDefault();
        const input = document.getElementById("messageInput");
        const message = input.value.trim();
        if (!message) return;

        connection.invoke("SendMessage", roomName, currentUserName, message)
            .catch(err => console.error(err.toString()));

        input.value = "";
    });

    // Удаление сообщения
    window.deleteMessage = (id) => {
        if (confirm("Удалить сообщение?")) {
            connection.invoke("DeleteMessage", id)
                .catch(err => console.error(err.toString()));
        }
    };

    // Выход из комнаты
    leaveBtn.addEventListener("click", async () => {
        if (confirm("Вы действительно хотите покинуть комнату?")) {
            try {
                await connection.invoke("LeaveRoom", roomName, currentUserName);
                window.location.href = "/";
            } catch (err) {
                console.error(err.toString());
            }
        }
    });
}
