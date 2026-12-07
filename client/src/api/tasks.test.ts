import { beforeEach, describe, expect, it, vi } from "vitest";
import { request } from "@/api/client";
import {
  createTask,
  deleteTask,
  listTasks,
  updateTask,
} from "@/api/tasks";
import type { CreateTaskDto, UpdateTaskDto } from "@/types";

vi.mock("@/api/client", () => ({
  request: vi.fn(),
}));

const requestMock = vi.mocked(request);

const projectTask = {
  id: 11,
  projectId: 7,
  title: "Write tests",
  description: "Cover the API",
  status: 1,
  priority: 1,
  dueAt: "2026-12-31T00:00:00.000Z",
  createdAt: "2026-01-10T10:00:00.000Z",
  updatedAt: "2026-01-11T10:00:00.000Z",
};

const createInput: CreateTaskDto = {
  groupId: "7",
  title: "Write tests",
  description: "Cover the API",
  status: "doing",
  priority: "high",
  dueDate: "2026-12-31T00:00:00.000Z",
};

const updateInput: UpdateTaskDto = {
  title: "Write more tests",
  status: "done",
  priority: "low",
};

beforeEach(() => {
  requestMock.mockReset();
});

describe("tasks api", () => {
  it("lists and maps tasks for one project", async () => {
    requestMock.mockResolvedValue([
      projectTask,
      { ...projectTask, id: 12, projectId: 9 },
    ]);

    const result = await listTasks("7");

    expect(requestMock).toHaveBeenCalledWith("/api/Tasks");
    expect(result).toEqual([
      {
        id: "11",
        groupId: "7",
        title: "Write tests",
        description: "Cover the API",
        status: "doing",
        priority: "high",
        dueDate: "2026-12-31T00:00:00.000Z",
        createdAt: "2026-01-10T10:00:00.000Z",
        updatedAt: "2026-01-11T10:00:00.000Z",
      },
    ]);
  });

  it("coerces a null task list to an empty array", async () => {
    requestMock.mockResolvedValue(null);

    await expect(listTasks("7")).resolves.toEqual([]);
  });

  it("creates a task with the backend status and priority values", async () => {
    requestMock.mockResolvedValue(undefined);

    await createTask(createInput);

    expect(requestMock).toHaveBeenCalledWith("/api/Tasks", {
      method: "POST",
      body: JSON.stringify({
        projectId: 7,
        title: "Write tests",
        description: "Cover the API",
        status: 1,
        priority: 1,
        dueAt: "2026-12-31T00:00:00.000Z",
      }),
    });
  });

  it("updates a task with the backend status and priority values", async () => {
    requestMock.mockResolvedValue(undefined);

    await updateTask("11", updateInput);

    expect(requestMock).toHaveBeenCalledWith("/api/Tasks/11", {
      method: "PUT",
      body: JSON.stringify({
        title: "Write more tests",
        description: undefined,
        status: 2,
        priority: 4,
        dueAt: undefined,
      }),
    });
  });

  it("deletes a task", async () => {
    requestMock.mockResolvedValue(undefined);

    await deleteTask("11");

    expect(requestMock).toHaveBeenCalledWith("/api/Tasks/11", {
      method: "DELETE",
    });
  });
});
