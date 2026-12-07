import { describe, expect, it } from "vitest";
import {
  formatDate,
  getTaskPriorityColor,
  getTaskStatusColor,
  getTaskStatusLabel,
  taskPriorityColors,
  taskStatusLabels,
} from "@/lib/taskUtils";

describe("task status label", () => {
  it.each(Object.entries(taskStatusLabels))(
    "returns the label for %s",
    (status, label) => {
      expect(getTaskStatusLabel(status as keyof typeof taskStatusLabels)).toBe(
        label,
      );
    },
  );
});

describe("task status color", () => {
  it("returns the status classes", () => {
    expect(getTaskStatusColor("todo")).toContain("slate");
    expect(getTaskStatusColor("doing")).toContain("blue");
    expect(getTaskStatusColor("done")).toContain("emerald");
  });
});

describe("task priority color", () => {
  it.each(Object.entries(taskPriorityColors))(
    "returns the classes for %s",
    (priority, color) => {
      expect(
        getTaskPriorityColor(priority as keyof typeof taskPriorityColors),
      ).toBe(color);
    },
  );
});

describe("formatDate", () => {
  it("formats an ISO date", () => {
    expect(formatDate("2026-12-31T00:00:00.000Z")).toBe("Dec 31, 2026");
  });

  it("handles missing and invalid values", () => {
    expect(formatDate()).toBe("No due date");
    expect(formatDate("not-a-date")).toBe("No due date");
  });
});
