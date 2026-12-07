import { useState } from "react";
import { useQueries, useQuery } from "@tanstack/react-query";
import { FolderPlus, Layers, LoaderCircle, Plus } from "lucide-react";
import { useNavigate } from "react-router-dom";
import { listGroups } from "@/api/groups";
import { listTasks } from "@/api/tasks";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { GroupCard } from "@/features/groups/GroupCard";
import { GroupFormDialog } from "@/features/groups/GroupFormDialog";
import type { Group } from "@/types";

export function MainPage() {
  const navigate = useNavigate();
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingGroup, setEditingGroup] = useState<Group | undefined>();

  const groupsQuery = useQuery({
    queryKey: ["groups"],
    queryFn: listGroups,
  });

  const taskQueries = useQueries({
    queries: (groupsQuery.data ?? []).map((group) => ({
      queryKey: ["tasks", group.id],
      queryFn: () => listTasks(group.id),
    })),
  });

  function openCreate() {
    setEditingGroup(undefined);
    setDialogOpen(true);
  }

  function openEdit(group: Group) {
    setEditingGroup(group);
    setDialogOpen(true);
  }

  return (
    <div className="space-y-8">
      <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
        <div>
          <p className="text-sm font-medium text-primary">Workspace</p>
          <h1 className="mt-1 text-3xl font-semibold tracking-tight">Groups</h1>
          <p className="mt-2 text-muted-foreground">
            Browse your groups and jump into their tasks.
          </p>
        </div>
        <Button onClick={openCreate} size="lg">
          <Plus />
          New group
        </Button>
      </div>

      {groupsQuery.isPending && (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {[0, 1, 2, 3, 4, 5].map((item) => (
            <Card key={item} className="h-36 animate-pulse gap-4 py-5">
              <div className="mx-5 h-5 w-40 rounded bg-muted" />
              <div className="mx-5 h-4 w-28 rounded bg-muted" />
              <div className="mx-5 mt-auto h-6 w-20 rounded bg-muted" />
            </Card>
          ))}
        </div>
      )}

      {groupsQuery.isError && (
        <Card className="items-center gap-3 py-12 text-center">
          <LoaderCircle className="size-7 text-destructive" />
          <div>
            <p className="font-medium">Could not load groups</p>
            <p className="mt-1 text-sm text-muted-foreground">
              {groupsQuery.error.message}
            </p>
          </div>
          <Button variant="outline" onClick={() => groupsQuery.refetch()}>
            Try again
          </Button>
        </Card>
      )}

      {groupsQuery.isSuccess && groupsQuery.data.length === 0 && (
        <Card className="items-center gap-4 border-dashed py-16 text-center">
          <span className="flex size-14 items-center justify-center rounded-full bg-muted text-muted-foreground">
            <FolderPlus className="size-7" />
          </span>
          <div>
            <p className="text-lg font-semibold">
              No groups yet. Tap + to create one.
            </p>
            <p className="mt-1 text-sm text-muted-foreground">
              Create your first group to start organizing tasks.
            </p>
          </div>
          <Button onClick={openCreate}>
            <Plus />
            Create group
          </Button>
        </Card>
      )}

      {groupsQuery.isSuccess && groupsQuery.data.length > 0 && (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {groupsQuery.data.map((group, index) => (
            <GroupCard
              key={group.id}
              group={group}
              taskCount={taskQueries[index]?.data?.length ?? 0}
              onEdit={openEdit}
              onOpen={(selected) => navigate(`/groups/${selected.id}`)}
            />
          ))}
        </div>
      )}

      <div className="flex items-center gap-2 text-xs text-muted-foreground">
        <Layers className="size-3.5" />
        {groupsQuery.data?.length ?? 0} groups in your workspace
      </div>

      <GroupFormDialog
        key={editingGroup?.id ?? "create"}
        open={dialogOpen}
        onOpenChange={(nextOpen) => {
          setDialogOpen(nextOpen);
          if (!nextOpen) {
            setEditingGroup(undefined);
          }
        }}
        group={editingGroup}
      />
    </div>
  );
}
