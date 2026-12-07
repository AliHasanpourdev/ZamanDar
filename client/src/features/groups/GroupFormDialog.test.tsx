import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { createGroup } from "@/api/groups";
import { GroupFormDialog } from "@/features/groups/GroupFormDialog";

vi.mock("@/api/groups", () => ({
  listGroups: vi.fn(),
  createGroup: vi.fn(),
  updateGroup: vi.fn(),
  deleteGroup: vi.fn(),
}));

const createGroupMock = vi.mocked(createGroup);

function renderDialog(onOpenChange = vi.fn()) {
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false } },
  });

  render(
    <QueryClientProvider client={queryClient}>
      <GroupFormDialog open onOpenChange={onOpenChange} />
    </QueryClientProvider>,
  );

  return { onOpenChange };
}

beforeEach(() => {
  createGroupMock.mockReset();
});

describe("GroupFormDialog", () => {
  it("submits the group name to createGroup", async () => {
    createGroupMock.mockResolvedValue({
      id: "1",
      name: "Alpha",
      userId: "1",
      createdAt: "2026-01-10T10:00:00.000Z",
    });
    const user = userEvent.setup();
    const { onOpenChange } = renderDialog();

    await user.type(screen.getByLabelText("Name"), "Alpha");
    await user.click(screen.getByRole("button", { name: "Create group" }));

    await waitFor(() =>
      expect(createGroupMock).toHaveBeenCalledWith({ name: "Alpha" }),
    );
    await waitFor(() => expect(onOpenChange).toHaveBeenCalledWith(false));
  });

  it("shows the API error and keeps the dialog open", async () => {
    createGroupMock.mockRejectedValue(new Error("Project creation failed"));
    const user = userEvent.setup();
    const { onOpenChange } = renderDialog();

    await user.type(screen.getByLabelText("Name"), "Alpha");
    await user.click(screen.getByRole("button", { name: "Create group" }));

    expect(
      await screen.findByText("Project creation failed"),
    ).toBeInTheDocument();
    expect(onOpenChange).not.toHaveBeenCalledWith(false);
  });
});
