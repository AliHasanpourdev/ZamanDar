import { ListFilter, X } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Label } from "@/components/ui/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import type { TaskPriority, TaskStatus } from "@/types";

export type StatusFilter = TaskStatus | "all";
export type PriorityFilter = TaskPriority | "all";

interface TaskFiltersProps {
  status: StatusFilter;
  priority: PriorityFilter;
  onStatusChange: (status: StatusFilter) => void;
  onPriorityChange: (priority: PriorityFilter) => void;
  onClear: () => void;
}

export function TaskFilters({
  status,
  priority,
  onStatusChange,
  onPriorityChange,
  onClear,
}: TaskFiltersProps) {
  const hasFilters = status !== "all" || priority !== "all";

  return (
    <div className="flex flex-wrap items-end gap-3 rounded-lg border bg-card p-3">
      <div className="flex items-center gap-2 text-sm font-medium text-muted-foreground">
        <ListFilter className="size-4" />
        Filter
      </div>
      <div className="space-y-1.5">
        <Label htmlFor="status-filter" className="text-xs">
          Status
        </Label>
        <Select
          value={status}
          onValueChange={(value) => onStatusChange(value as StatusFilter)}
        >
          <SelectTrigger id="status-filter" size="sm" className="w-[140px]">
            <SelectValue />
          </SelectTrigger>
          <SelectContent>
            <SelectItem value="all">All statuses</SelectItem>
            <SelectItem value="todo">To do</SelectItem>
            <SelectItem value="doing">Doing</SelectItem>
            <SelectItem value="done">Done</SelectItem>
          </SelectContent>
        </Select>
      </div>
      <div className="space-y-1.5">
        <Label htmlFor="priority-filter" className="text-xs">
          Priority
        </Label>
        <Select
          value={priority}
          onValueChange={(value) => onPriorityChange(value as PriorityFilter)}
        >
          <SelectTrigger id="priority-filter" size="sm" className="w-[140px]">
            <SelectValue />
          </SelectTrigger>
          <SelectContent>
            <SelectItem value="all">All priorities</SelectItem>
            <SelectItem value="low">Low</SelectItem>
            <SelectItem value="medium">Medium</SelectItem>
            <SelectItem value="high">High</SelectItem>
          </SelectContent>
        </Select>
      </div>
      {hasFilters && (
        <Button
          type="button"
          variant="ghost"
          size="sm"
          className="mb-0.5"
          onClick={onClear}
        >
          <X />
          Clear
        </Button>
      )}
    </div>
  );
}
