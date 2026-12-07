import { request } from "@/api/client";
import type { LoginRequest, RegisterRequest } from "@/types";

export async function login(input: LoginRequest) {
  await request<void>(
    "/api/Users/login?useCookies=true&useSessionCookies=true",
    {
      method: "POST",
      body: JSON.stringify({
        email: input.email,
        password: input.password,
      }),
    },
  );
}

export function logout() {
  return request<void>("/api/Users/logout", {
    method: "POST",
    body: JSON.stringify({}),
  });
}

export function register(input: RegisterRequest) {
  return request<void>("/api/Users/register", {
    method: "POST",
    body: JSON.stringify(input),
  });
}
