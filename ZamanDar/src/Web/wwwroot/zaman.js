document.addEventListener("change", (event) => {
    if (event.target.matches(".task-checkbox")) event.target.form.requestSubmit();
});

const reminders = document.querySelector("#task-reminders");
if (reminders) {
    let previous;
    async function refreshReminders() {
        try {
            const response = await fetch(reminders.dataset.url, { cache: "no-store" });
            if (!response.ok || response.redirected) return;
            const due = await response.json();
            const signature = JSON.stringify(due);
            if (signature === previous) return;
            previous = signature;
            const items = due.map((task) => {
                const item = document.createElement("li");
                const link = document.createElement("a");
                link.href = task.url;
                link.textContent = task.title;
                item.append(link);
                return item;
            });
            reminders.hidden = items.length === 0;
            reminders.querySelector("ul").replaceChildren(...items);
        } catch {
        } finally {
            setTimeout(refreshReminders, 10000);
        }
    }
    refreshReminders();
}
