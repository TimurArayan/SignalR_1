if (!window.chatConnection) {
    window.chatConnection = new signalR.HubConnectionBuilder()
        .withUrl("/chathub")
        .build();

    const connection = window.chatConnection;
    const messagesList = document.getElementById("messagesList");
    const sendForm = document.getElementById("sendForm");

    const currentUserName = document.body.dataset.user;
    const currentUserRole = document.body.dataset.role;
    const currentUserId = document.body.dataset.userid;
    const roomName = document.body.dataset.roomname;

    const receivedMessageIds = new Set();

    connection.on("ReceiveMessage", (id, user, message, roomCreatorId) => {
        if (receivedMessageIds.has(id)) return;
        receivedMessageIds.add(id);

        const msg = document.createElement("li");
        msg.id = `msg-${id}`;
        msg.className = "mb-2";
        msg.innerHTML = `<strong>${user}:</strong> ${message}`;

        // Показываем кнопку удаления, если можно
        let canDelete = currentUserRole === "Admin" || 
                        (currentUserRole === "Moderator" && roomCreatorId === currentUserId);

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

    connection.on("DeleteMessage", (messageId) => {
        const msg = document.getElementById(`msg-${messageId}`);
        if (msg) msg.remove();
    });

    async function start() {
        try {
            await connection.start();
            await connection.invoke("JoinRoom", roomName);
        } catch (err) {
            console.error(err.toString());
            setTimeout(start, 5000);
        }
    }

    start();

    sendForm.addEventListener("submit", e => {
        e.preventDefault();
        const input = document.getElementById("messageInput");
        const message = input.value.trim();
        if (!message) return;

        connection.invoke("SendMessage", roomName, currentUserName, message)
            .catch(err => console.error(err.toString()));

        input.value = "";
    });

    window.deleteMessage = (id) => {
        if (confirm("Удалить сообщение?")) {
            connection.invoke("DeleteMessage", id)
                .catch(err => console.error(err.toString()));
        }
    };
}
