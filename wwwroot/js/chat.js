"use strict";

let connection = null;

function getFieldValue(id) {
    return document.getElementById(id)?.value?.trim() || "";
}

function isHubConnected() {
    return typeof signalR !== "undefined"
        && connection
        && connection.state === signalR.HubConnectionState.Connected;
}

function invokeHub(methodName, ...args) {
    if (!isHubConnected()) {
        console.error("SignalR is not connected. Message was not sent.");
        alert("Chat connection is not ready. Please wait a moment and try again.");
        return Promise.resolve();
    }

    return connection.invoke(methodName, ...args).catch(function (err) {
        console.error(err.toString());
        alert("Failed to send message. Please try again.");
    });
}

function getInitial(name) {
    return (name && name.length > 0) ? name.charAt(0).toUpperCase() : "?";
}

function scrollChatToBottom() {
    const chatBox = document.getElementById("chatBox");
    if (chatBox) {
        // Immediate scroll
        chatBox.scrollTop = chatBox.scrollHeight;
        
        // Timeout scroll to account for layout rendering delays, especially on mobile
        setTimeout(() => {
            chatBox.scrollTop = chatBox.scrollHeight;
            window.scrollTo(0, document.body.scrollHeight);
        }, 100);
    }
}

function formatTime(isoString) {
    if (!isoString) {
        const now = new Date();
        return now.toLocaleTimeString([], { hour: "2-digit", minute: "2-digit", hour12: true });
    }
    const d = new Date(isoString);
    return d.toLocaleTimeString([], { hour: "2-digit", minute: "2-digit", hour12: true });
}

function formatTimeTitle(isoString) {
    if (!isoString) return "";
    const d = new Date(isoString);
    return d.toLocaleDateString([], { day: "2-digit", month: "short", year: "numeric" })
         + ", " + d.toLocaleTimeString([], { hour: "2-digit", minute: "2-digit", second: "2-digit", hour12: true });
}

function appendMessageBubble(options) {
    const ul = document.getElementById("messagesList");
    if (!ul) return;

    const li = document.createElement("li");
    li.className = `message-item ${options.itemClass}`;

    const div = document.createElement("div");
    div.className = `message-bubble ${options.bubbleClass}`;

    const timeDisplay  = formatTime(options.sentDateIso);
    const timeFullTitle = formatTimeTitle(options.sentDateIso);

    div.innerHTML = `<div class="message-author">${options.author}</div>`
                  + `<div class="message-text">${options.text}</div>`
                  + `<div class="message-meta">`
                  + `<span class="message-time" title="${timeFullTitle}">${timeDisplay}</span>`
                  + `</div>`;

    li.appendChild(div);
    ul.appendChild(li);
    scrollChatToBottom();
}

function appendPrivateMessage(messageText, isSelf, displayName, sentDateIso) {
    appendMessageBubble({
        itemClass: isSelf ? "message-self" : "message-other",
        bubbleClass: isSelf ? "bubble-self" : "bubble-other",
        author: displayName,
        text: messageText,
        sentDateIso: sentDateIso
    });
}

function appendGroupMessage(senderName, messageText, isSelf) {
    appendMessageBubble({
        itemClass: isSelf ? "message-self" : "message-other",
        bubbleClass: isSelf ? "bubble-group-self" : "bubble-group-other",
        author: isSelf ? "You" : senderName,
        text: messageText
    });
}

function appendBroadcastMessage(senderName, messageText, isSelf, sentDateIso) {
    appendMessageBubble({
        itemClass: isSelf ? "message-self" : "message-broadcast",
        bubbleClass: isSelf ? "bubble-broadcast-self" : "bubble-broadcast",
        author: isSelf ? "You" : senderName,
        text: messageText,
        sentDateIso: sentDateIso
    });
}

function sendPrivateMessage() {
    const currentUserId = getFieldValue("currentUserId");
    const receiverId = getFieldValue("receiverId");
    const messageInput = document.getElementById("messageInput");
    const messageText = messageInput?.value.trim();

    if (!messageText || !currentUserId || !receiverId) return;

    // Clear input immediately; the hub callback (isSelf=true) will append the bubble with server timestamp
    messageInput.value = "";
    invokeHub("SendPrivateMessage", parseInt(currentUserId), parseInt(receiverId), messageText);
}

function sendGroupMessage() {
    const currentUserId = getFieldValue("currentUserId");
    const groupId = getFieldValue("groupId");
    const currentUserName = getFieldValue("currentUserName") || "You";
    const messageInput = document.getElementById("messageInput");
    const messageText = messageInput?.value.trim();

    if (!messageText || !currentUserId || !groupId) return;

    appendGroupMessage(currentUserName, messageText, true);
    messageInput.value = "";
    invokeHub("SendGroupMessage", parseInt(groupId), parseInt(currentUserId), messageText);
}

function sendBroadcastMessage() {
    const currentUserId = getFieldValue("currentUserId");
    const messageInput = document.getElementById("messageInput");
    const messageText = messageInput?.value.trim();

    if (!messageText || !currentUserId) return;

    messageInput.value = "";
    invokeHub("BroadcastMessage", parseInt(currentUserId), messageText);
}

function openCreateGroupModal() {
    const modal = new bootstrap.Modal(document.getElementById("createGroupModal"));
    modal.show();
}

function createGroup() {
    const currentUserId = getFieldValue("currentUserId");
    const groupNameInput = document.getElementById("groupNameInputModal");
    const groupName = groupNameInput?.value.trim();

    if (!groupName || !currentUserId) return;

    groupNameInput.value = "";
    invokeHub("CreateGroup", groupName, parseInt(currentUserId));
    
    // Hide modal
    const modalEl = document.getElementById("createGroupModal");
    const modal = bootstrap.Modal.getInstance(modalEl);
    if(modal) modal.hide();
}

function joinActiveGroup() {
    const currentUserId = getFieldValue("currentUserId");
    const groupId = getFieldValue("groupId");

    if (!currentUserId || !groupId) return Promise.resolve();

    return connection.invoke("JoinGroup", parseInt(groupId), parseInt(currentUserId)).catch(function (err) {
        console.error("JoinGroup failed:", err.toString());
    });
}

function wireSidebarTabs() {
    document.querySelectorAll(".chat-tab").forEach(function (tab) {
        tab.addEventListener("click", function () {
            const target = tab.getAttribute("data-tab");

            document.querySelectorAll(".chat-tab").forEach(function (item) {
                item.classList.toggle("active", item.getAttribute("data-tab") === target);
            });

            document.querySelectorAll(".chat-tab-panel").forEach(function (panel) {
                panel.classList.toggle("active", panel.id === "tab-" + target);
            });
        });
    });
}

function addOnlineUser(userId, userName) {
    const list = document.getElementById("onlineUsersList");
    const currentUserId = getFieldValue("currentUserId");
    if (!list || !currentUserId || parseInt(userId) === parseInt(currentUserId)) return;
    if (document.getElementById("user-li-" + userId)) return;

    const empty = list.querySelector(".chat-empty");
    if (empty) empty.remove();

    const li = document.createElement("li");
    li.innerHTML = `
        <a href="/Chat/PrivateChat?receiverId=${userId}" class="chat-list-item" id="user-li-${userId}">
            <div class="chat-avatar">${getInitial(userName)}</div>
            <div class="chat-list-body">
                <div class="chat-list-name">${userName}</div>
                <div class="chat-list-preview">Tap to start chatting</div>
            </div>
            <span class="online-dot" title="Online"></span>
        </a>`;
    list.appendChild(li);
}

function addGroupToList(groupId, groupName) {
    const list = document.getElementById("groupsList");
    if (!list || document.getElementById("group-li-" + groupId)) return;

    const empty = list.querySelector(".chat-empty");
    if (empty) empty.remove();

    const li = document.createElement("li");
    li.innerHTML = `
        <a href="/Chat/GroupChat?groupId=${groupId}" class="chat-list-item" id="group-li-${groupId}">
            <div class="chat-avatar chat-avatar-group">${getInitial(groupName)}</div>
            <div class="chat-list-body">
                <div class="chat-list-name">${groupName}</div>
                <div class="chat-list-preview">Group chat</div>
            </div>
        </a>`;
    list.appendChild(li);
}

function wireChatUi() {
    document.getElementById("sendPrivateMessageBtn")?.addEventListener("click", sendPrivateMessage);
    document.getElementById("sendGroupMessageBtn")?.addEventListener("click", sendGroupMessage);
    document.getElementById("sendBroadcastMessageBtn")?.addEventListener("click", sendBroadcastMessage);
    document.getElementById("createGroupBtn")?.addEventListener("click", createGroup);

    document.getElementById("privateMessageForm")?.addEventListener("submit", function (event) {
        event.preventDefault();
        sendPrivateMessage();
    });

    document.getElementById("groupMessageForm")?.addEventListener("submit", function (event) {
        event.preventDefault();
        sendGroupMessage();
    });

    document.getElementById("broadcastMessageForm")?.addEventListener("submit", function (event) {
        event.preventDefault();
        sendBroadcastMessage();
    });

    document.getElementById("createGroupForm")?.addEventListener("submit", function (event) {
        event.preventDefault();
        createGroup();
    });

    document.getElementById("messageInput")?.addEventListener("keydown", function (event) {
        if (event.key === "Enter") {
            event.preventDefault();
            if (document.getElementById("sendPrivateMessageBtn")) sendPrivateMessage();
            else if (document.getElementById("sendGroupMessageBtn")) sendGroupMessage();
            else if (document.getElementById("sendBroadcastMessageBtn")) sendBroadcastMessage();
        }
    });

    wireSidebarTabs();
    scrollChatToBottom();
}

// Group Management Drawer
function openGroupManagement() {
    const panel = document.getElementById("groupManagementPanel");
    if (panel) panel.classList.add("open");
}

function closeGroupManagement() {
    const panel = document.getElementById("groupManagementPanel");
    if (panel) panel.classList.remove("open");
}

function promptEditGroupName() {
    const groupId = getFieldValue("groupId");
    const currentUserId = getFieldValue("currentUserId");
    const newName = prompt("Enter new group name:");
    if (newName && newName.trim()) {
        invokeHub("EditGroupName", parseInt(groupId), parseInt(currentUserId), newName.trim());
    }
}

function deleteGroup() {
    if (!confirm("Are you sure you want to completely delete this group? This cannot be undone.")) return;
    const groupId = getFieldValue("groupId");
    const currentUserId = getFieldValue("currentUserId");
    invokeHub("DeleteGroup", parseInt(groupId), parseInt(currentUserId));
}

function openAddMemberModal() {
    const groupId = getFieldValue("groupId");
    if (!groupId) return;

    // Fetch non-members via AJAX
    fetch(`/Chat/GetNonMembers?groupId=${groupId}`)
        .then(res => res.json())
        .then(data => {
            const select = document.getElementById("newMemberSelect");
            select.innerHTML = '<option value="">Select user...</option>';
            data.forEach(u => {
                select.innerHTML += `<option value="${u.userId}">${u.userName}</option>`;
            });
            const modal = new bootstrap.Modal(document.getElementById("addMemberModal"));
            modal.show();
        })
        .catch(err => {
            console.error(err);
            alert("Failed to load users.");
        });
}

function submitAddMember() {
    const groupId = getFieldValue("groupId");
    const currentUserId = getFieldValue("currentUserId");
    const targetUserId = document.getElementById("newMemberSelect").value;
    
    if (!targetUserId) return;

    invokeHub("AddGroupMember", parseInt(groupId), parseInt(currentUserId), parseInt(targetUserId));
    
    const modalEl = document.getElementById("addMemberModal");
    const modal = bootstrap.Modal.getInstance(modalEl);
    if(modal) modal.hide();
}

function removeGroupMember(targetUserId) {
    if (!confirm("Remove this user from the group?")) return;
    const groupId = getFieldValue("groupId");
    const currentUserId = getFieldValue("currentUserId");
    invokeHub("RemoveGroupMember", parseInt(groupId), parseInt(currentUserId), parseInt(targetUserId));
}

function leaveGroup() {
    if (!confirm("Are you sure you want to leave this group?")) return;
    const groupId = getFieldValue("groupId");
    const currentUserId = getFieldValue("currentUserId");
    invokeHub("LeaveGroup", parseInt(groupId), parseInt(currentUserId));
}

function setGroupAdmin(targetUserId, isAdmin) {
    const groupId = getFieldValue("groupId");
    const currentUserId = getFieldValue("currentUserId");
    invokeHub("SetGroupAdmin", parseInt(groupId), parseInt(currentUserId), parseInt(targetUserId), isAdmin);
}

function startSignalR() {
    if (typeof signalR === "undefined") {
        console.error("SignalR library failed to load.");
        return;
    }

    connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();

    connection.on("UserConnected", function (userId, userName) {
        // Try to find existing item and update its dot/preview to online
        const existing = document.getElementById("user-li-" + userId);
        if (existing) {
            // Swap offline-dot -> online-dot
            const dot = existing.querySelector(".offline-dot");
            if (dot) {
                dot.className = "online-dot";
                dot.title = "Online";
            }
            const preview = existing.querySelector(".chat-list-preview");
            if (preview) preview.textContent = "Online";
        } else {
            // New user that wasn't in the DB when page loaded — add them
            addOnlineUser(userId, userName);
        }
    });

    connection.on("UserDisconnected", function (userId) {
        // Keep the user visible but switch dot to grey (offline)
        const item = document.getElementById("user-li-" + userId);
        if (item) {
            const dot = item.querySelector(".online-dot");
            if (dot) {
                dot.className = "offline-dot";
                dot.title = "Offline";
            }
            const preview = item.querySelector(".chat-list-preview");
            if (preview) preview.textContent = "Offline";
        }
    });

    connection.on("ReceivePrivateMessage", function (senderOrReceiverId, messageText, isSelf, sentDateIso, status) {
        const receiverId = getFieldValue("receiverId");
        if (!receiverId) return;
        
        if (isSelf) {
            // Hub echo back to sender — append with the real server timestamp
            appendPrivateMessage(messageText, true, "You", sentDateIso);
            return;
        }
        if (parseInt(receiverId) !== senderOrReceiverId) return;
        
        const receiverName = getFieldValue("receiverName") || ("User " + senderOrReceiverId);
        appendPrivateMessage(messageText, false, receiverName, sentDateIso);
    });

    connection.on("GroupCreated", function (newGroupId, groupName, isCreator) {
        addGroupToList(newGroupId, groupName);
        if (isCreator) {
            window.location.href = `/Chat/GroupChat?groupId=${newGroupId}`;
        }
    });

    // --- New Group Management Event Handlers ---

    connection.on("GroupNameUpdated", function (updatedGroupId, newName) {
        // Update sidebar item if it exists
        const listItem = document.getElementById(`group-li-${updatedGroupId}`);
        if (listItem) {
            listItem.querySelector(".chat-list-name").textContent = newName;
            listItem.querySelector(".chat-avatar").textContent = getInitial(newName);
        }
        
        // If we are currently on this group's page, update headers
        const currentGroupId = getFieldValue("groupId");
        if (currentGroupId && parseInt(currentGroupId) === updatedGroupId) {
            document.getElementById("chatHeaderGroupName").textContent = newName;
            document.getElementById("panelGroupName").textContent = newName;
            document.querySelector(".chat-header .chat-avatar").textContent = getInitial(newName);
            document.querySelector(".group-management-body .chat-avatar").textContent = getInitial(newName);
            document.title = "Group - " + newName;
        }
    });

    connection.on("GroupDeleted", function (deletedGroupId) {
        // Remove from sidebar
        const listItem = document.getElementById(`group-li-${deletedGroupId}`);
        if (listItem) listItem.parentElement.remove();

        // If we are on the deleted group page, redirect
        const currentGroupId = getFieldValue("groupId");
        if (currentGroupId && parseInt(currentGroupId) === deletedGroupId) {
            alert("This group has been deleted by an admin.");
            window.location.href = "/Chat/Index";
        }
    });

    connection.on("GroupMemberAdded", function (updatedGroupId, userId, userName) {
        const currentGroupId = getFieldValue("groupId");
        if (currentGroupId && parseInt(currentGroupId) === updatedGroupId) {
            // Append to members list
            const list = document.getElementById("groupMembersList");
            if (list && !document.getElementById(`member-li-${userId}`)) {
                const isSelf = parseInt(getFieldValue("currentUserId")) === userId;
                
                // Add the new member element. In a real app we might re-render or add dropdowns here if we are admin,
                // but a simple reload is often safer for complex state. 
                // For a smooth UI, we just reload the page to get the correct admin dropdowns, or dynamically inject.
                // Doing a quick location reload for simplicity to ensure all ViewBag flags are correct.
                window.location.reload();
            }
        }
    });

    connection.on("GroupMemberRemoved", function (updatedGroupId, userId) {
        const currentGroupId = getFieldValue("groupId");
        if (currentGroupId && parseInt(currentGroupId) === updatedGroupId) {
            const memberItem = document.getElementById(`member-li-${userId}`);
            if (memberItem) memberItem.remove();
        }
    });

    connection.on("RemovedFromGroup", function (updatedGroupId) {
        // If I was removed, remove it from my sidebar
        const listItem = document.getElementById(`group-li-${updatedGroupId}`);
        if (listItem) listItem.parentElement.remove();

        const currentGroupId = getFieldValue("groupId");
        if (currentGroupId && parseInt(currentGroupId) === updatedGroupId) {
            alert("You are no longer a member of this group.");
            window.location.href = "/Chat/Index";
        }
    });

    connection.on("AddedToGroup", function (addedGroupId, groupName) {
        // Add to sidebar
        addGroupToList(addedGroupId, groupName);
    });

    connection.on("GroupAdminStatusChanged", function (updatedGroupId, userId, isAdmin) {
        const currentGroupId = getFieldValue("groupId");
        if (currentGroupId && parseInt(currentGroupId) === updatedGroupId) {
            // Simplest way to sync UI state (badges, dropdown actions) is a reload.
            window.location.reload();
        }
    });

    // --- End Group Management ---

    connection.on("ReceiveGroupMessage", function (incomingGroupId, senderId, senderName, messageText) {
        const groupId = getFieldValue("groupId");
        const currentUserId = getFieldValue("currentUserId");
        if (!groupId || parseInt(groupId) !== incomingGroupId) return;

        const isSelf = parseInt(currentUserId) === senderId;
        if (isSelf) return;

        appendGroupMessage(senderName, messageText, false);
    });

    connection.on("ReceiveBroadcastMessage", function (senderId, senderName, messageText) {
        if (document.getElementById("isBroadcastPage")) {
            const currentUserId = getFieldValue("currentUserId");
            const isSelf = currentUserId && parseInt(currentUserId) === senderId;
            appendBroadcastMessage(senderName || ("User " + senderId), messageText, isSelf);
        }
    });

    connection.onreconnected(function () {
        const currentUserId = getFieldValue("currentUserId");
        if (currentUserId) {
            connection.invoke("ConnectUser", parseInt(currentUserId)).catch(console.error);
        }
        joinActiveGroup();
    });

    connection.start().then(function () {
        console.log("Connected to SignalR");

        const currentUserId = getFieldValue("currentUserId");
        if (currentUserId) {
            connection.invoke("ConnectUser", parseInt(currentUserId)).catch(function (err) {
                console.error(err.toString());
            });
        }

        return joinActiveGroup();
    }).catch(function (err) {
        console.error("SignalR connection failed:", err.toString());
    });
}

wireChatUi();
startSignalR();
