import type { TaskPriority, TaskStatus } from "@/types";

export const taskStatusLabels: Record<TaskStatus, string> = {
  todo: "To do",
  doing: "Doing",
  done: "Done",
};

export const taskStatusColors: Record<TaskStatus, string> = {
  todo: "border-slate-200 bg-slate-100 text-slate-700",
  doing: "border-blue-200 bg-blue-100 text-blue-700",
  done: "border-emerald-200 bg-emerald-100 text-emerald-700",
};

export const taskPriorityColors: Record<TaskPriority, string> = {
  low: "border-slate-200 bg-slate-50 text-slate-600",
  medium: "border-amber-200 bg-amber-50 text-amber-700",
  high: "border-red-200 bg-red-50 text-red-700",
};

export function getTaskStatusLabel(status: TaskStatus) {
  return taskStatusLabels[status];
}

export function getTaskStatusColor(status: TaskStatus) {
  return taskStatusColors[status];
}

export function getTaskPriorityColor(priority: TaskPriority) {
  return taskPriorityColors[priority];
}

export function formatDate(value?: string) {
  if (!value) {
    return "No due date";
  }

  const date = new Date(value);
  if (Number.isNaN(date.getTime())) {
    return "No due date";
  }

  return new Intl.DateTimeFormat("en-US", {
    month: "short",
    day: "numeric",
    year: "numeric",
    timeZone: "UTC",
  }).format(date);
}
