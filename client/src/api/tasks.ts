import { request } from "@/api/client";
import type {
  CreateTaskDto,
  Task,
  TaskPriority,
  TaskStatus,
  UpdateTaskDto,
} from "@/types";

interface ProjectTaskDto {
  id: number;
  projectId: number;
  title: string;
  description?: string;
  status: number;
  priority: number;
  dueAt?: string;
  createdAt: string;
  updatedAt: string;
}

const statusToApi: Record<TaskStatus, number> = {
  todo: 0,
  doing: 1,
  done: 2,
};

const priorityToApi: Record<TaskPriority, number> = {
  low: 4,
  medium: 2,
  high: 1,
};

function statusFromApi(status: number): TaskStatus {
  if (status === 1) {
    return "doing";
  }
  if (status >= 2) {
    return "done";
  }
  return "todo";
}

function priorityFromApi(priority: number): TaskPriority {
  if (priority <= 1) {
    return "high";
  }
  if (priority >= 4) {
    return "low";
  }
  return "medium";
}

function toTask(task: ProjectTaskDto): Task {
  return {
    id: String(task.id),
    groupId: String(task.projectId),
    title: task.title,
    description: task.description,
    status: statusFromApi(task.status),
    priority: priorityFromApi(task.priority),
    dueDate: task.dueAt,
    createdAt: task.createdAt,
    updatedAt: task.updatedAt,
  };
}

export async function listTasks(groupId: string) {
  const tasks = await request<ProjectTaskDto[] | null>("/api/Tasks");
  return (tasks ?? [])
    .filter((task) => String(task.projectId) === groupId)
    .map(toTask);
}

export function createTask(input: CreateTaskDto) {
  return request<void>("/api/Tasks", {
    method: "POST",
    body: JSON.stringify({
      projectId: Number(input.groupId),
      title: input.title,
      description: input.description,
      status: statusToApi[input.status],
      priority: priorityToApi[input.priority],
      dueAt: input.dueDate,
    }),
  });
}

export function updateTask(id: string, input: UpdateTaskDto) {
  return request<void>(`/api/Tasks/${id}`, {
    method: "PUT",
    body: JSON.stringify({
      title: input.title,
      description: input.description,
      status: statusToApi[input.status],
      priority: priorityToApi[input.priority],
      dueAt: input.dueDate,
    }),
  });
}

export function deleteTask(id: string) {
  return request<void>(`/api/Tasks/${id}`, {
    method: "DELETE",
  });
}
