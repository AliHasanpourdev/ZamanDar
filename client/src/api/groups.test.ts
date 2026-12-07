import { beforeEach, describe, expect, it, vi } from "vitest";
import { request } from "@/api/client";
import {
  createGroup,
  deleteGroup,
  listGroups,
  updateGroup,
} from "@/api/groups";

vi.mock("@/api/client", () => ({
  request: vi.fn(),
}));

const requestMock = vi.mocked(request);

const project = {
  id: 7,
  ownerId: 3,
  name: "Alpha",
  createdAt: "2026-01-10T10:00:00.000Z",
};

beforeEach(() => {
  requestMock.mockReset();
});

describe("groups api", () => {
  it("lists projects as groups", async () => {
    requestMock.mockResolvedValue([project]);

    const result = await listGroups();

    expect(requestMock).toHaveBeenCalledWith("/api/Projects");
    expect(result).toEqual([
      {
        id: "7",
        name: "Alpha",
        userId: "3",
        createdAt: "2026-01-10T10:00:00.000Z",
      },
    ]);
  });

  it("coerces a null project list to an empty array", async () => {
    requestMock.mockResolvedValue(null);

    await expect(listGroups()).resolves.toEqual([]);
  });

  it("creates a project", async () => {
    requestMock.mockResolvedValue(8);

    const result = await createGroup({ name: "Beta" });

    expect(requestMock).toHaveBeenCalledWith("/api/Projects", {
      method: "POST",
      body: JSON.stringify({ name: "Beta" }),
    });
    expect(result.id).toBe("8");
    expect(result.name).toBe("Beta");
  });

  it("updates a project", async () => {
    requestMock.mockResolvedValue(undefined);

    await updateGroup("7", { name: "Gamma" });

    expect(requestMock).toHaveBeenCalledWith("/api/Projects/7", {
      method: "PUT",
      body: JSON.stringify({ name: "Gamma" }),
    });
  });

  it("deletes a project", async () => {
    requestMock.mockResolvedValue(undefined);

    await deleteGroup("7");

    expect(requestMock).toHaveBeenCalledWith("/api/Projects/7", {
      method: "DELETE",
    });
  });
});
