
const form = document.getElementById("taskForm");
const input = document.getElementById("titleInput");
const taskList = document.getElementById("taskList");
const message = document.getElementById("message");

async function loadTasks() {
    try {
        message.textContent = "Loading tasks...";

        const tasks = await getTasks();

        taskList.innerHTML = "";

        if (tasks.length === 0) {
            message.textContent = "No tasks yet. Add your first task.";
            return;
        }

        message.textContent = "";

        tasks.forEach(task => {
            const item = document.createElement("li");

            const title = document.createElement("span");
            title.textContent = task.title;

            const editButton = document.createElement("button");
            editButton.textContent = "Edit";

            editButton.onclick = async function () {
                const newTitle = prompt("Enter new task title:", task.title);

                if (newTitle === null || newTitle.trim() === "") {
                    return;
                }

                try {
                    await updateTask(task.id, {
                        title: newTitle.trim()
                    });

                    await loadTasks();
                } catch (error) {
                    message.textContent = error.message;
                }
            };

            const deleteButton = document.createElement("button");
            deleteButton.textContent = "Delete";

            deleteButton.onclick = async function () {
                try {
                    await deleteTask(task.id);
                    await loadTasks();
                } catch (error) {
                    message.textContent = error.message;
                }
            };

            item.append(title);
            item.append(editButton);
            item.append(deleteButton);

            taskList.append(item);
        });

    } catch (error) {
        message.textContent = "Could not load tasks. Try again.";
    }
}

form.addEventListener("submit", async function (event) {
    event.preventDefault();

    const title = input.value.trim();

    if (!title) {
        message.textContent = "Enter a task title.";
        input.focus();
        return;
    }

    try {
        await createTask(title);
        form.reset();
        message.textContent = "Task added successfully.";
        await loadTasks();

    } catch (error) {
        message.textContent = error.message;
    }
});

loadTasks();
