import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, Route, Routes } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { listGroups } from "@/api/groups";
import { createTask, listTasks } from "@/api/tasks";
import { GroupDetailPage } from "@/features/tasks/GroupDetailPage";
import type { Group, Task } from "@/types";

vi.mock("@/api/groups", () => ({
  listGroups: vi.fn(),
  createGroup: vi.fn(),
  updateGroup: vi.fn(),
  deleteGroup: vi.fn(),
}));

vi.mock("@/api/tasks", () => ({
  listTasks: vi.fn(),
  createTask: vi.fn(),
  updateTask: vi.fn(),
  deleteTask: vi.fn(),
}));

const group: Group = {
  id: "g1",
  name: "Alpha",
  userId: "u1",
  createdAt: "2026-01-10T10:00:00.000Z",
};

const task: Task = {
  id: "t1",
  groupId: "g1",
  title: "First task",
  description: "Existing task",
  status: "todo",
  priority: "high",
  dueDate: "2026-12-31T00:00:00.000Z",
  createdAt: "2026-01-10T10:00:00.000Z",
  updatedAt: "2026-01-10T10:00:00.000Z",
};

const addedTask: Task = {
  id: "t2",
  groupId: "g1",
  title: "Write tests",
  status: "todo",
  priority: "medium",
  createdAt: "2026-01-11T10:00:00.000Z",
  updatedAt: "2026-01-11T10:00:00.000Z",
};

function renderGroupDetailPage() {
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false } },
  });

  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={["/groups/g1"]}>
        <Routes>
          <Route path="/groups/:id" element={<GroupDetailPage />} />
        </Routes>
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

beforeEach(() => {
  vi.mocked(listGroups).mockReset();
  vi.mocked(listTasks).mockReset();
  vi.mocked(createTask).mockReset();
  vi.mocked(listGroups).mockResolvedValue([group]);
});

describe("GroupDetailPage", () => {
  it("renders tasks for the group", async () => {
    vi.mocked(listTasks).mockResolvedValue([task]);
    renderGroupDetailPage();

    expect(await screen.findByText("First task")).toBeInTheDocument();
    expect(screen.getByText("Alpha")).toBeInTheDocument();
    expect(screen.getByText("High")).toBeInTheDocument();
    expect(screen.getByText("To do")).toBeInTheDocument();
  });

  it("adds a task from the form dialog", async () => {
    vi.mocked(listTasks)
      .mockResolvedValueOnce([task])
      .mockResolvedValue([task, addedTask]);
    vi.mocked(createTask).mockResolvedValue(undefined);
    const user = userEvent.setup();
    renderGroupDetailPage();

    await screen.findByText("First task");
    await user.click(screen.getByRole("button", { name: "New task" }));
    await user.type(await screen.findByLabelText("Title"), "Write tests");
    await user.click(screen.getByRole("button", { name: "Create task" }));

    await waitFor(() =>
      expect(createTask).toHaveBeenCalledWith({
        groupId: "g1",
        title: "Write tests",
        description: undefined,
        status: "todo",
        priority: "medium",
        dueDate: undefined,
      }),
    );
    expect(await screen.findByText("Write tests")).toBeInTheDocument();
  });
});
