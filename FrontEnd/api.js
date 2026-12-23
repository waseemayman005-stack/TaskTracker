
const API = "https://localhost:7134";

async function getTasks() {
    const response = await fetch(API + "/api/Tasks");

    if (!response.ok) {
        throw new Error("HTTP " + response.status);
    }

    const tasks = await response.json();
    return tasks;
}

async function createTask(title) {
    const response = await fetch(API + "/api/Tasks", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({ title })
    });

    if (!response.ok) {
        throw new Error("HTTP " + response.status);
    }

    return await response.json();
}

async function updateTask(id, changes) {
    const response = await fetch(API + "/api/Tasks/" + id, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(changes)
    });

    if (!response.ok) {
        throw new Error("HTTP " + response.status);
    }
}

async function deleteTask(id) {
    const response = await fetch(API + "/api/Tasks/" + id, {
        method: "DELETE"
    });

    if (!response.ok) {
        throw new Error("HTTP " + response.status);
    }
}
