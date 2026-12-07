import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { listGroups } from "@/api/groups";
import { listTasks } from "@/api/tasks";
import { MainPage } from "@/features/groups/MainPage";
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

const groups: Group[] = [
  {
    id: "1",
    name: "Alpha",
    userId: "1",
    createdAt: "2026-01-10T10:00:00.000Z",
  },
  {
    id: "2",
    name: "Beta",
    userId: "1",
    createdAt: "2026-02-10T10:00:00.000Z",
  },
];

const task: Task = {
  id: "1",
  groupId: "1",
  title: "First task",
  status: "todo",
  priority: "high",
  createdAt: "2026-01-10T10:00:00.000Z",
  updatedAt: "2026-01-10T10:00:00.000Z",
};

function renderMainPage() {
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false } },
  });

  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={["/"]}>
        <MainPage />
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

beforeEach(() => {
  vi.mocked(listGroups).mockReset();
  vi.mocked(listTasks).mockReset();
});

describe("MainPage", () => {
  it("renders groups and their task counts", async () => {
    vi.mocked(listGroups).mockResolvedValue(groups);
    vi.mocked(listTasks).mockImplementation(async (groupId) =>
      groupId === "1" ? [task] : [],
    );
    renderMainPage();

    expect(await screen.findByText("Alpha")).toBeInTheDocument();
    expect(screen.getByText("Beta")).toBeInTheDocument();
    expect(await screen.findByText("1 task")).toBeInTheDocument();
    expect(await screen.findByText("0 tasks")).toBeInTheDocument();
  });

  it("renders the empty state for an empty group list", async () => {
    vi.mocked(listGroups).mockResolvedValue([]);
    vi.mocked(listTasks).mockResolvedValue([]);
    renderMainPage();

    expect(
      await screen.findByText("No groups yet. Tap + to create one."),
    ).toBeInTheDocument();
    expect(screen.queryByText("Could not load groups")).not.toBeInTheDocument();
  });

  it("renders the error state only when the query fails", async () => {
    vi.mocked(listGroups).mockRejectedValue(new Error("Network down"));
    vi.mocked(listTasks).mockResolvedValue([]);
    renderMainPage();

    expect(await screen.findByText("Could not load groups")).toBeInTheDocument();
    expect(screen.queryByText("No groups yet. Tap + to create one.")).toBeNull();
  });
});
