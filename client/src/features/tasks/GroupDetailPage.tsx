import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import {
  ArrowLeft,
  ClipboardList,
  LoaderCircle,
  Pencil,
  Plus,
} from "lucide-react";
import { Link, useParams } from "react-router-dom";
import { listGroups } from "@/api/groups";
import { listTasks } from "@/api/tasks";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { GroupFormDialog } from "@/features/groups/GroupFormDialog";
import { TaskCard } from "@/features/tasks/TaskCard";
import {
  TaskFilters,
  type PriorityFilter,
  type StatusFilter,
} from "@/features/tasks/TaskFilters";
import { TaskFormDialog } from "@/features/tasks/TaskFormDialog";
import type { Task } from "@/types";

export function GroupDetailPage() {
  const { id = "" } = useParams<{ id: string }>();
  const [statusFilter, setStatusFilter] = useState<StatusFilter>("all");
  const [priorityFilter, setPriorityFilter] =
    useState<PriorityFilter>("all");
  const [groupDialogOpen, setGroupDialogOpen] = useState(false);
  const [taskDialogOpen, setTaskDialogOpen] = useState(false);
  const [editingTask, setEditingTask] = useState<Task | undefined>();

  const groupsQuery = useQuery({
    queryKey: ["groups"],
    queryFn: listGroups,
  });

  const tasksQuery = useQuery({
    queryKey: ["tasks", id],
    queryFn: () => listTasks(id),
    enabled: Boolean(id),
  });

  const group = groupsQuery.data?.find((item) => item.id === id);

  const tasks = tasksQuery.data ?? [];
  const filteredTasks = tasks.filter(
    (task) =>
      (statusFilter === "all" || task.status === statusFilter) &&
      (priorityFilter === "all" || task.priority === priorityFilter),
  );

  function openCreateTask() {
    setEditingTask(undefined);
    setTaskDialogOpen(true);
  }

  function openEditTask(task: Task) {
    setEditingTask(task);
    setTaskDialogOpen(true);
  }

  function clearFilters() {
    setStatusFilter("all");
    setPriorityFilter("all");
  }

  return (
    <div className="space-y-6">
      <Button variant="ghost" size="sm" className="-ml-2 w-fit" asChild>
        <Link to="/">
          <ArrowLeft />
          Back to groups
        </Link>
      </Button>

      {groupsQuery.isError && (
        <Card className="items-center gap-3 py-12 text-center">
          <p className="font-medium">Could not load this group</p>
          <p className="text-sm text-muted-foreground">
            {groupsQuery.error.message}
          </p>
          <Button variant="outline" onClick={() => groupsQuery.refetch()}>
            Try again
          </Button>
        </Card>
      )}

      {groupsQuery.isSuccess && !group && (
        <Card className="items-center gap-4 py-16 text-center">
          <ClipboardList className="size-8 text-muted-foreground" />
          <div>
            <p className="text-lg font-semibold">Group not found</p>
            <p className="mt-1 text-sm text-muted-foreground">
              It may have been deleted or no longer exists.
            </p>
          </div>
          <Button asChild>
            <Link to="/">Return to groups</Link>
          </Button>
        </Card>
      )}

      {group && (
        <>
          <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
            <div>
              <p className="text-sm font-medium text-primary">Group</p>
              <div className="mt-1 flex flex-wrap items-center gap-2">
                <h1 className="text-3xl font-semibold tracking-tight">
                  {group.name}
                </h1>
                <Button
                  variant="ghost"
                  size="icon"
                  className="size-8"
                  aria-label="Edit group name"
                  onClick={() => setGroupDialogOpen(true)}
                >
                  <Pencil />
                </Button>
              </div>
              <p className="mt-2 text-muted-foreground">
                {tasks.length} {tasks.length === 1 ? "task" : "tasks"} in this
                group.
              </p>
            </div>
            <Button size="lg" onClick={openCreateTask}>
              <Plus />
              New task
            </Button>
          </div>

          <TaskFilters
            status={statusFilter}
            priority={priorityFilter}
            onStatusChange={setStatusFilter}
            onPriorityChange={setPriorityFilter}
            onClear={clearFilters}
          />

          {tasksQuery.isPending && (
            <Card className="items-center gap-3 py-12 text-center text-muted-foreground">
              <LoaderCircle className="size-6 animate-spin" />
              Loading tasks...
            </Card>
          )}

          {tasksQuery.isError && (
            <Card className="items-center gap-3 py-12 text-center">
              <p className="font-medium">Could not load tasks</p>
              <p className="text-sm text-muted-foreground">
                {tasksQuery.error.message}
              </p>
              <Button variant="outline" onClick={() => tasksQuery.refetch()}>
                Try again
              </Button>
            </Card>
          )}

          {tasksQuery.isSuccess && tasks.length === 0 && (
            <Card className="items-center gap-4 border-dashed py-16 text-center">
              <span className="flex size-14 items-center justify-center rounded-full bg-muted text-muted-foreground">
                <ClipboardList className="size-7" />
              </span>
              <div>
                <p className="text-lg font-semibold">No tasks yet</p>
                <p className="mt-1 text-sm text-muted-foreground">
                  Add the first task to get this group moving.
                </p>
              </div>
              <Button onClick={openCreateTask}>
                <Plus />
                Add task
              </Button>
            </Card>
          )}

          {tasksQuery.isSuccess && tasks.length > 0 && filteredTasks.length === 0 && (
            <Card className="items-center gap-3 py-12 text-center">
              <p className="font-medium">No matching tasks</p>
              <p className="text-sm text-muted-foreground">
                Try changing or clearing the filters.
              </p>
              <Button variant="outline" onClick={clearFilters}>
                Clear filters
              </Button>
            </Card>
          )}

          {filteredTasks.length > 0 && (
            <div className="grid gap-3">
              {filteredTasks.map((task) => (
                <TaskCard key={task.id} task={task} onEdit={openEditTask} />
              ))}
            </div>
          )}

          <GroupFormDialog
            key={group.id}
            open={groupDialogOpen}
            onOpenChange={setGroupDialogOpen}
            group={group}
          />

          <TaskFormDialog
            key={editingTask?.id ?? "create"}
            open={taskDialogOpen}
            onOpenChange={(nextOpen) => {
              setTaskDialogOpen(nextOpen);
              if (!nextOpen) {
                setEditingTask(undefined);
              }
            }}
            groupId={id}
            task={editingTask}
          />
        </>
      )}
    </div>
  );
}
