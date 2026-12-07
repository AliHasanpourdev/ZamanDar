import { request } from "@/api/client";
import type { CreateGroupDto, Group, UpdateGroupDto } from "@/types";

interface ProjectDto {
  id: number;
  ownerId: number;
  name: string;
  createdAt: string;
}

function toGroup(project: ProjectDto): Group {
  return {
    id: String(project.id),
    name: project.name,
    userId: String(project.ownerId),
    createdAt: project.createdAt,
  };
}

export async function listGroups() {
  const projects = await request<ProjectDto[] | null>("/api/Projects");
  return (projects ?? []).map(toGroup);
}

export async function createGroup(input: CreateGroupDto) {
  const id = await request<number>("/api/Projects", {
    method: "POST",
    body: JSON.stringify({ name: input.name }),
  });

  return {
    id: String(id),
    name: input.name,
    userId: "",
    createdAt: new Date().toISOString(),
  } satisfies Group;
}

export async function updateGroup(id: string, input: UpdateGroupDto) {
  await request<void>(`/api/Projects/${id}`, {
    method: "PUT",
    body: JSON.stringify({ name: input.name }),
  });

  return {
    id,
    name: input.name,
    userId: "",
    createdAt: new Date().toISOString(),
  } satisfies Group;
}

export function deleteGroup(id: string) {
  return request<void>(`/api/Projects/${id}`, {
    method: "DELETE",
  });
}
